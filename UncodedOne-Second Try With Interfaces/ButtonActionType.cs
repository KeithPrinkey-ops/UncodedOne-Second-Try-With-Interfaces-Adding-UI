using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UncodedOne_Second_Try_With_Interfaces
{
    //NEW CODE WRITTEN 12/27/2026
    //enum is already a top-level type (like a class, struct, or tuple) that can be user-defined,
    //so it goes straight inside the namespace of its own file.
    //the enum DOES NOT need to go inside a class.

    public enum ButtonActionType
    {
        DoNothingButton, //the first item in the enum is its default value, which is DoNothingButton.
        AttackButton,
        EquipGearButton,
        GearBasedAttackButton
    }
    //now I can use an enum for a variables type.
    //E.g. ButtonActionType next = ButtonActionType.AttackButton;
    
}
