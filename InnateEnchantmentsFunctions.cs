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

namespace InnateEnchantments
{
    public class InnateEnchantmentsFunctions
    {


        public static bool CardShouldBeInnate(CardData card)
        {
            return card.HasCardType(Enums.CardType.Enchantment) && (card.CardClass == Enums.CardClass.Special ||
                                                                (card.CardClass == Enums.CardClass.Monster && ApplyToMonsterEnchantments.Value) ||
                                                                (card.CardClass != Enums.CardClass.Monster && ApplyToNonSpecialEnchantments.Value)
                                                                );


        }

    }
}

