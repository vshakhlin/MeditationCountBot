using System.Text.Json;
using System.Text.RegularExpressions;

using Telegram.Bot.Types;

namespace MeditationCountBot.Services;

public class LogReader : ILogReader
{
    public const string LogsPath = "../backup/logs";
    
    public List<Message> ReadLogs(string logPath, string logFile)
    {
        var result = new List<Message>();
        var logs = System.IO.File.ReadAllLines(Path.Combine(logPath, logFile));
        var regexp = new Regex(@"\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3}\s\+\d{2}:\d{2}\s\[INF\]\s{""message_id");
        foreach (var logLine in logs)
        {
            if (regexp.IsMatch(logLine))
            {
                var logLineReplace = regexp.Replace(logLine, "{\"message_id");
                Message update;
                try
                {
                    //update = JsonConvert.DeserializeObject<Update>(logLineReplace);
                    update = JsonSerializer.Deserialize<Message>(logLineReplace);
                }
                catch
                {
                    try
                    {
                        //update = JsonConvert.DeserializeObject<Update>(logLineReplace + "}");
                        update = JsonSerializer.Deserialize<Message>(logLineReplace + "}");
                    }
                    catch
                    {
                        try
                        {
                            var jsonNode =
                                JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonNode>(logLineReplace);

                            if (jsonNode["ForwardOrigin"] != null)
                            {
                                jsonNode["ForwardOrigin"] = null;
                            }

                            if (jsonNode["ReplyToMessage"] != null)
                            {
                                jsonNode["ReplyToMessage"]["ForwardOrigin"] = null;
                            }

                            update = JsonSerializer.Deserialize<Message>(jsonNode.ToString());
                        }
                        catch
                        {
                            update = null;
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