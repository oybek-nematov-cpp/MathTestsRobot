using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MathTestsRobot.Controllers.Backgrounds
{
    public class Robot : BackgroundService
    {
        private static long? userChatId = null; 
        private static bool autoMessageEnabled = false; 

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var botClient = new TelegramBotClient("8426054708:AAGD19MBJ00FEvcuIf7cmt6_rXby55H6fhc");

            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>()
            };

            botClient.StartReceiving(
                HandleUpdateAsync,
                HandleErrorAsync,
                receiverOptions,
                stoppingToken
            );

            var me = await botClient.GetMe();
            Console.WriteLine($"Bot ishga tushdi: @{me.Username}");

            _ = Task.Run(async () =>
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    if (userChatId != null && autoMessageEnabled)
                    {
                        await botClient.SendMessage(
                            chatId: userChatId.Value,
                            text: $"⏰ Avtomatik xabar: {DateTime.Now}",
                            cancellationToken: stoppingToken
                        );
                    }

                    await Task.Delay(10000, stoppingToken); 
                }
            }, stoppingToken);
        }

        static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Message is not { } message) return;
            if (message.Text is not { } messageText) return;

            Console.WriteLine($"Yangi xabar: {message.Chat.Id} | {messageText}");

            userChatId = message.Chat.Id; // chatId ni saqlaymiz

            if (messageText.Equals("/start", StringComparison.OrdinalIgnoreCase))
            {
                autoMessageEnabled = true;
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "✅ Avtomatik xabar yuborish boshlandi (har 10 sekundda).",
                    cancellationToken: cancellationToken
                );
            }
            else if (messageText.Equals("/stop", StringComparison.OrdinalIgnoreCase))
            {
                autoMessageEnabled = false;
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "⛔ Avtomatik xabar yuborish to‘xtatildi.",
                    cancellationToken: cancellationToken
                );
            }
            else
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"Siz yozdingiz: {messageText}",
                    cancellationToken: cancellationToken
                );
            }
        }

        static Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Xatolik: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}
