namespace TKM;

public class Game_Main
{

    public Dictionary<string, int> karakterler = new Dictionary<string, int>()
    {
        ["taş"] = 0,
        ["kağıt"] = 1,
        ["makas"] = 2,
    };

    List<string> game_status = ["berabere", "kazandınız", "kaybettiniz"];

    public void Game(string secim)
    {
        Random rand = new Random();
        int random_index = rand.Next(karakterler.Count());
        KeyValuePair<string, int> random_secim = karakterler.ElementAt(random_index);
        string bilgisayar_key = random_secim.Key;
        int bilgisayar_val = random_secim.Value;
        int val = karakterler[secim];
        string status = "";


        switch (val)
        {
            case 0: // oyuncu taş 
                switch (bilgisayar_val)
                {
                    case 0:
                        status = game_status[0]; // berabere
                        break;
                    case 1: // oyuncu kağıt 
                        status = game_status[2]; // kaybetti 
                        break;
                    case 2: // oyuncu makas 
                        status = game_status[1]; // kazandı 
                        break;
                }
                break;

            case 1: // oyuncu kağıt 
                switch (bilgisayar_val)
                {
                    case 0:
                        status = game_status[1];
                        break;
                    case 1:
                        status = game_status[0];
                        break;
                    case 2:
                        status = game_status[2];
                        break;
                }
                break;

            case 2: // oyuncu makas 
                switch (bilgisayar_val)
                {
                    case 0:
                        status = game_status[2];
                        break;
                    case 1:
                        status = game_status[1];
                        break;
                    case 2:
                        status = game_status[0];
                        break;
                }
                break;
        }

        Console.WriteLine(status);
    }
}
