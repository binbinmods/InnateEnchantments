using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
// using static Obeliskial_Essentials.Essentials;
using System;
using static InnateEnchantments.Plugin;
using static InnateEnchantments.InnateEnchantmentsFunctions;
using System.Collections.Generic;
using static Functions;
using UnityEngine;
// using Photon.Pun;
using TMPro;
using System.Linq;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;
// using Unity.TextMeshPro;

// Make sure your namespace is the same everywhere
namespace InnateEnchantments
{

    [HarmonyPatch] // DO NOT REMOVE/CHANGE - This tells your plugin that this is part of the mod

    public class InnateEnchantmentsPatches
    {
        public static bool devMode = false; //DevMode.Value;
        public static bool bSelectingPerk = false;
        public static bool IsHost()
        {
            return GameManager.Instance.IsMultiplayer() && NetworkManager.Instance.IsMaster();
        }




        [HarmonyPostfix]
        [HarmonyPatch(typeof(Globals), "CreateGameContent")]
        public static void CreateGameContentPostfix()
        {
            if (!EnableMod.Value)
            {
                return;
            }
            Dictionary<string, CardData> cards = Traverse.Create(Globals.Instance).Field("_Cards").GetValue<Dictionary<string, CardData>>();
            Dictionary<string, CardData> cardsNew = new(cards);
            Dictionary<string, CardData> cardsSource = Traverse.Create(Globals.Instance).Field("_CardsSource").GetValue<Dictionary<string, CardData>>();
            Dictionary<string, CardData> cardsSourceNew = new(cardsSource);
            foreach (KeyValuePair<string, CardData> card in cards)
            {
                string cardName = card.Key;
                CardData cardData = card.Value;
                if (CardShouldBeInnate(card.Value))
                {
                    cardData.Innate = true;
                    cardsNew[cardName] = cardData;
                }
            }

            foreach (KeyValuePair<string, CardData> card in cardsSource)
            {
                string cardName = card.Key;
                CardData cardData = card.Value;
                if (CardShouldBeInnate(card.Value))
                {
                    cardData.Innate = true;
                    cardsSourceNew[cardName] = cardData;
                }
            }

            Traverse.Create(Globals.Instance).Field("_Cards").SetValue(cardsNew);
            Traverse.Create(Globals.Instance).Field("_CardsSource").SetValue(cardsSourceNew);

        }



    }
}