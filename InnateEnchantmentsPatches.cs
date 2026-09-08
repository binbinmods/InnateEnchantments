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
using Cards;
using System.Collections;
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
        [HarmonyPatch(typeof(Globals), "CreateGameContentRoutine")]
        public static void CreateGameContentRoutinePostfix(ref IEnumerator __result)
        {
            if (EnableMod.Value)
            {
                try
                {
                    // LogDebug("Running CreateGameContentPostfix after the original enumerator has finished");
                    __result = RunAfter(__result, CreateGameContentPostfix);
                    // LogDebug("CreateGameContentPostfix has been run");
                }
                catch (System.Exception e)
                {
                    LogError($"Error: {e.Message}");
                    LogError($"Stack trace: {e.StackTrace}");
                }
            }
            else
            {
                LogDebug("Mod is disabled. Returning.");
            }
        }


        public static void CreateGameContentPostfix()
        {

            LogDebug("Checking cards to make innate...");
            Dictionary<string, CardRealtimeData> cards = Traverse.Create(Globals.Instance).Field("_Cards").GetValue<Dictionary<string, CardRealtimeData>>();
            Dictionary<string, CardRealtimeData> cardsNew = new(cards);
            Dictionary<string, CardDataNew> cardsSource = Traverse.Create(Globals.Instance).Field("_CardsSource").GetValue<Dictionary<string, CardDataNew>>();
            Dictionary<string, CardDataNew> cardsSourceNew = new(cardsSource);

            if (cards == null)
            {
                LogError("Cards Dictionary is null");
                return;
            }
            if (cardsSource == null)
            {
                LogError("CardsSource Dictionary is null");
                return;
            }

            HashSet<string> cardsUpdated = new();

            foreach (KeyValuePair<string, CardRealtimeData> card in cards)
            {
                string cardName = card.Key;
                CardRealtimeData cardData = card.Value;

                if (CardShouldBeInnate(cardData))
                {
                    SetInnateFlag(cardData);
                    cardsNew[cardName] = cardData;
                    if (!cardsUpdated.Contains(cardData.CardName)) LogDebug($"Card {cardData.CardName} has been updated. Innate is {cardData.HasFlag(CustomFlags.Innate)}.");
                    cardsUpdated.Add(cardData.CardName);
                }
            }

            foreach (KeyValuePair<string, CardDataNew> card in cardsSource)
            {
                string cardName = card.Key;
                CardDataNew cardData = card.Value;
                if (CardShouldBeInnate(cardData))
                {
                    SetInnateFlag(cardData);
                    cardsSourceNew[cardName] = cardData;
                }
            }

            Traverse.Create(Globals.Instance).Field("_Cards").SetValue(cardsNew);
            Traverse.Create(Globals.Instance).Field("_CardsSource").SetValue(cardsSourceNew);

            LogDebug("Cards Dictionary has been updated");

        }




    }
}