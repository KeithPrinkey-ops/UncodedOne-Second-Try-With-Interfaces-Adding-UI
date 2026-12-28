using System.Reflection.Metadata;
using UncodedOne_Second_Try_With_Interfaces;


namespace GameUI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //create the players
            IPlayer player1 = new HumanPlayer();
            IPlayer player2 = new HumanPlayer();

            //create your parties and add characters
            Party heroes = new Party();
            heroes.Characters.Add(new TrueProgrammer("BRIAN", null));
            heroes.Characters.Add(new Skeleton(null));
            Party monsters = new Party();
            monsters.Characters.Add(new Skeleton(null));

            //start game by adding a Sword to the heroes party in index 0 of GearCollection list.
            //NOTE: for gear to work, I need to change the .CSV file so that's where gear is loaded from.
            heroes.GearCollection.Add(new Sword()); //placeholder code

            Battle battle = new Battle(player1, player2, heroes, monsters);

            //NEW CODE WRITTEN 12/23/2026
            GameUI newGame = new GameUI(battle);

            //GAME EXECUTION
            //should this run inside a while loop, while the battle is not over?
            //StartBattle() calls StartIndividualTurn() on the first character 
            battle.StartBattle(battle);

            //instead of calling UpdateUI() below, have each
            //Button click method fire UI after its logic runs.
            //newGame.UpdateUI();

            Application.Run(newGame);
            //APPLICATION.RUN STARTS THE GAMEUI WINDOW

            //button clicks happen after the window is already running...
            //so CompleteTurn() method should be called after Application.Run

            //<listen for which button is clicked>
            //<execute that button's logic>
            battle.SubmitPlayerAction(newGame.LastButtonClicked);

            battle.CompleteTurn(battle);


            //<character's turn has ended now>
            //<go to the next character in the Party>
            //battle.GetNextCharacter


        }
        //<unsubscribe from the event CharacterTurnChanged?>


    }
}