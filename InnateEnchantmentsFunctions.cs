using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
// using Obeliskial_Content;
// using Obeliskial_Essentials;
using System.IO;
using static UnityEngine.Mathf;
using UnityEngine.TextCore.LowLevel;
using static InnateEnchantments.Plugin;
using System.Collections.ObjectModel;
using UnityEngine;
using Cards;

namespace InnateEnchantments
{
    public class InnateEnchantmentsFunctions
    {


        public static bool CardShouldBeInnate(CardRealtimeData card)
        {
            return card.HasCardType(Enums.CardType.Enchantment) && (card.CardClass == Enums.CardClass.Special ||
                                                                (card.CardClass == Enums.CardClass.Monster && ApplyToMonsterEnchantments.Value) ||
                                                                (card.CardClass != Enums.CardClass.Monster && ApplyToNonSpecialEnchantments.Value)
                                                                );
        }

        public static bool CardShouldBeInnate(CardDataNew card)
        {
            return card.CardType == Enums.CardType.Enchantment && (card.CardClass == Enums.CardClass.Special ||
                                                                (card.CardClass == Enums.CardClass.Monster && ApplyToMonsterEnchantments.Value) ||
                                                                (card.CardClass != Enums.CardClass.Monster && ApplyToNonSpecialEnchantments.Value)
                                                                );
        }


        public static void SetInnateFlag(CardRealtimeData cardData)
        {
            Traverse flagsField = Traverse.Create(cardData).Field("flags");
            flagsField.SetValue(flagsField.GetValue<CustomFlags>() | CustomFlags.Innate);
        }

        public static void SetInnateFlag(CardDataNew cardData)
        {
            Traverse flagsField = Traverse.Create(cardData).Field("flags");
            flagsField.SetValue(flagsField.GetValue<CustomFlags>() | CustomFlags.Innate);
        }

    }
}

