using System.Text.Json;
using System.Text.RegularExpressions;
using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public class OldLogReader : IOldLogReader
{
    public const string LogsPath = "../backup/logs";
    
    public List<Update> ReadLogs(string logPath, string logFile)
    {
        var result = new List<Update>();
        var logs = System.IO.File.ReadAllLines(Path.Combine(logPath, logFile));
        var regexp = new Regex(@"\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3}\s\+\d{2}:\d{2}\s\[INF\]\s{""update_id");
        foreach (var logLine in logs)
        {
            if (regexp.IsMatch(logLine))
            {
                var logLineReplace = regexp.Replace(logLine, "{\"update_id");
                Update update;
                try
                {
                    //update = JsonConvert.DeserializeObject<Update>(logLineReplace);
                    update = JsonSerializer.Deserialize<Update>(logLineReplace);
                }
                catch
                {
                    try
                    {
                        //update = JsonConvert.DeserializeObject<Update>(logLineReplace + "}");
                        update = JsonSerializer.Deserialize<Update>(logLineReplace + "}");
                    }
                    catch
                    {
                        try
                        {
                            //update = JsonConvert.DeserializeObject<Update>(logLineReplace + "}}");
                             update = JsonSerializer.Deserialize<Update>(logLineReplace + "}}");
                        }
                        catch
                        {
                            try
                            {
                                //update = JsonConvert.DeserializeObject<Update>(logLineReplace + "}}}");
                                update = JsonSerializer.Deserialize<Update>(logLineReplace + "}}}");
                            }
                            catch
                            {
                                try
                                {
                                    var jsonNode =
                                        JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonNode>(logLineReplace);
                                    if (jsonNode["Message"] != null)
                                    {
                                        jsonNode["Message"]["ForwardOrigin"] = null;
                                        if (jsonNode["Message"]["ReplyToMessage"] != null)
                                        {
                                            jsonNode["Message"]["ReplyToMessage"]["ForwardOrigin"] = null;
                                        }
                                    }
                                    if (jsonNode["EditedMessage"] != null)
                                    {
                                        jsonNode["EditedMessage"]["ForwardOrigin"] = null;
                                        if (jsonNode["EditedMessage"]["ReplyToMessage"] != null)
                                        {
                                            jsonNode["EditedMessage"]["ReplyToMessage"]["ForwardOrigin"] = null;
                                        }
                                    }

                                    update = JsonSerializer.Deserialize<Update>(jsonNode.ToString());
                                }
                                catch
                                {
                                    update = null;
                                }
                            }
                        }
                        
                    }
                }

                if (update != null)
                {
                    result.Add(update);
                }
            }
        }
        
        return result;
    }
}