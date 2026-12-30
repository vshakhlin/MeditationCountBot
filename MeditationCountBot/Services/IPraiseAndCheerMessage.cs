namespace MeditationCountBot.Services;

public interface IPraiseAndCheerMessage
{
    string GetRandomPraiseMessage(string lang);

    string GetRandomCheerMessage(string lang);
}