using System;
public class NimGame
{
    public bool CanWinNim(int n)
    {
        return n % 4 != 0;
    }
}
public class Program
{
    public static void Main (string[] args)
    {
       
        NimGame game = new NimGame();

        Console.WriteLine("--- Nim 遊戲必勝判斷 ---");

        // 1: 輸入 n = 4 (必輸)
        int n1 = 4;
        bool result1 = game.CanWinNim(n1);
        Console.WriteLine($"石頭數量為 {n1} 時，你能贏嗎？ -> {result1}");

        // 2: 輸入 n = 1 (必勝)
        int n2 = 1;
        bool result2 = game.CanWinNim(n2);
        Console.WriteLine($"石頭數量為 {n2} 時，你能贏嗎？ -> {result2}");

        // 3: 輸入 n = 8 (必輸)
        int n3 = 8;
        bool result3 = game.CanWinNim(n3);
        Console.WriteLine($"石頭數量為 {n3} 時，你能贏嗎？ -> {result3}");
    }
}
