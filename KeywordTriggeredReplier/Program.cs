using Bale;

namespace KeywordTriggeredReplier
{
    internal class Program
    {
        private const string BotToken = "Bot_Token";
        private const long GroupChatId = 69696969;
        private const string TargetName = "Test";
        private const string ReplyText = "ReplyToTest";

        static async Task Main(string[] args)
        {
            var client = new Client(BotToken);

            Console.WriteLine("Check My Github Page For More Useless Shit... \n" +
                "https://github.com/IliyaMhz \n" +
                "*********************************************************************** \n");

            int offset = 0;

            while (true)
            {
                var updates = await client.GetUpdates(offset);

                foreach (var update in updates)
                {
                    offset = update.update_id + 1;

                    if (update.message?.chat?.id == GroupChatId &&
                        update.message?.text?.Contains(TargetName) == true)
                    {
                        try
                        {
                            await client.SendMessage(
                                ChatID: GroupChatId,
                                text: ReplyText,
                                reply_to_id: update.message.id
                            );
                            Console.WriteLine($"Replied at: {DateTime.Now}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                    }
                }
            }
        }
    }
}
