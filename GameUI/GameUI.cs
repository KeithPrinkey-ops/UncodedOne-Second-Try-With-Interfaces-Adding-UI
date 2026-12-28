using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UncodedOne_Second_Try_With_Interfaces;

namespace GameUI
{
    public partial class GameUI : Form
    {
        //fields
        private Battle _battle;

        //NEW CODE WRITTEN 12/27/202
        //define a field that captures the last button clicked in the GameUI
        private ButtonActionType _lastButtonClicked;


        //properties
        public ButtonActionType LastButtonClicked { get; private set; }

        //constructor
        public GameUI(Battle battle)
        {
            InitializeComponent();
            //lblActionConfirmation.Text = "TEST";
            _battle = battle;

            //instantiate a new HumanPlayer object
            HumanPlayer player = new HumanPlayer();

            //NEW CODE WRITTEN 12/23/2026
            //SUBSCRIBES the HandleCharacterTurnChanged method to the event
            //+= here is not doing math. += is the event subscription operator
            _battle.CharacterTurnChanged += HandleCharacterTurnChanged;

            //NEW CODE WRITTEN 12/27/2026
            //QUESTION: do I need a SUBSCRIPTION to the event HandleButtonClicked; ?
            //technically I don't need GameUI to be a listener to HandleButtonClicked
            //for the Invoke method in SubmitPlayerAction to compile.

            //NEW CODE WRITTEN 12/26/2026
            //SUBSCRIBES the btnStandardAtk_Click to the button's Click event
            //_battle.AttackButtonClicked += btnStandardAtk_Click;

            //SUBSCRIBES the btnDoNothing_Click method to the button's Click event
            //do this by attaching the button's Click method to its Click event
            //_battle.DoNothingButtonClicked += btnDoNothing_Click;

            //SUBSCRIBES the btnEquipGear_Click method to the EquipGearButtonClicked event
            //_battle.EquipGearButtonClicked += btnEquipGear_Click;

            //SUBSCRIBES the btnGearBasedAttack_Click method to the GearBasedAttackButtonClicked event
            //_battle.GearBasedAttackButtonClicked += btnGearBasedAttack_Click;
        }

        //methods

        //NEW CODE WRITTEN 12/27/2026
        //this method that listens to and captures which button the human player clicked from the field.
        //it effectively captures/returns the action to supply to Battle later.
        public ButtonActionType HandleButtonClicked()
        {
            return _lastButtonClicked;
        }

        //NEW CODE WRITTEN 12/23/2026
        //attach the event CharacterTurnChanged to the method below.
        private void HandleCharacterTurnChanged(Character currentCharacter)
        {
            //announce the character's turn
            lblActionConfirmation.Text = $"It is {_battle.CurrentCharacter?.CharacterName.ToString()}'s turn";
        }

        //UPDATE UI method
        public void UpdateUI()
        {
            //this method should also update currentHP of ALL characters on the screen
            lblHero1CurrentHP.Text = _battle.Heroes.Characters[0].CurrentHitPoints.ToString();
            lblHero2CurrentHP.Text = _battle.Heroes.Characters[1].CurrentHitPoints.ToString();

            //update the UI to show the results of the attackAction (i.e. HP decremented)
            lblMonster1CurrentHP.Text = _battle.Monsters.Characters[0].CurrentHitPoints.ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void UserInterface_Load(object sender, EventArgs e)
        {

        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            //when the game starts, the current HP of all characters should be displayed. UpdateUI() does this.
            //calling UpdateUI() here removes duplicate code.
            UpdateUI();

            //remove the text from the Label lblCharacterDidNothing
            lblCharacterDidNothing.Text = "";

            //assign the TrueProgrammer's properties to the UI, left to right in UI
            lblHeroPartyChar1.Text = _battle.Heroes.Characters[0].CharacterName.ToString();
            lblHeroCharacter1MaxHP.Text = $"/ {_battle.Heroes.Characters[0].MaxHitPoints}";

            //assign the heroes Skeleton's properties to the UI
            lblHeroPartyChar2.Text = _battle.Heroes.Characters[1].CharacterName.ToString();
            lblHeroCharacter2MaxHP.Text = $"/ {_battle.Heroes.Characters[1].MaxHitPoints}";

            //assign the monsters Skeleton's properties to the UI
            lblMonsterPartyChar1.Text = _battle.Monsters.Characters[0].CharacterName.ToString();
            lblHeroCharacter3MaxHP.Text = $"/ {_battle.Monsters.Characters[0].MaxHitPoints}";
        }

        private void lblHeroPartyChar2_Click(object sender, EventArgs e)
        {

        }

        //Attack button
        private void btnStandardAtk_Click(object? sender, EventArgs e)
        {
            //KEITH'S RECOMMENDED ATTACK BUTTON LOGIC (works)
            //use var for any atack
            //var's type is inferred by the compiler at compile time
            //compiler will infer attack variable as being of type IAction (since AttackAction is an implementation of IAction)
            //for now, only the TrueProgrammer attacks, since the concept of the character's current turn doesn't exist yet.


            var attack = new AttackAction(_battle.CurrentCharacter.StandardAttack,
                    _battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0]);
            attack.PerformAction(_battle, _battle.CurrentCharacter);

            UpdateUI();

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.AttackButton, _battle);


        }

        private void lblCharacterIsTurn_Click(object sender, EventArgs e)
        {

        }

        //this button performs a do nothing action by calling PerformAction
        private void btnDoNothing_Click(object? sender, EventArgs e)
        {

            //first, need to declare a variable and instantiate a new DoNothing action
            //now the DoNothing object needs to perform the action
            var doNothing = new DoNothingAction();
            //this method doesn't know about TrueProgrammer
            doNothing.PerformAction(_battle, _battle.CurrentCharacter);

            //how do we reflect the text "{character.CharacterName} did NOTHING" in the UI?
            lblCharacterDidNothing.Text = _battle.CurrentCharacter.CharacterName.ToString() + " did NOTHING";

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.DoNothingButton, _battle);

            
        }

        //this button performs an Equip action
        private void btnEquipGear_Click(object? sender, EventArgs e)
        {
            //first, we need to declare a variable and instantiate a new EquipAction object
            var equip = new EquipGearAction();

            //have the equip action call perform action to perform it
            equip.PerformAction(_battle, _battle.CurrentCharacter);

            UpdateUI();

            //to reflect the character equipping gear, the equipped item's name goes in brackets
            //next to the character's name. leave this for later...

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.EquipGearButton, _battle);

            
        }
        private void btnGearBasedAttack_Click(object? sender, EventArgs e)
        {
            //FILL IN METHOD LOGIC ABOVE LATER...

            UpdateUI();

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.GearBasedAttackButton, _battle);

        }
    }
}
