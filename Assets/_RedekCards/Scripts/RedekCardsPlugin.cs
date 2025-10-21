using BepInEx;
using UnityEngine; // Potrzebne dla AssetBundle i GameObject
using Jotunn.Utils; // Potrzebne dla AssetUtils

// --- Atrybuty BepInEx ---
[BepInDependency("com.willis.rounds.unbound")]
[BepInDependency("pykess.rounds.plugins.moddingutils")]
[BepInDependency("pykess.rounds.plugins.cardchoicespawnuniquecardpatch")]

[BepInPlugin("com.Redek.Rounds.RedekCards", "RedekCards", "0.2.1")]

[BepInProcess("Rounds.exe")]

public class RedekCardsPlugin : BaseUnityPlugin
{
    // Inicjały moda
    internal static string modInitials = "FUS";

    // Pole do przechowywania naszego załadowanego AssetBundle
    internal static AssetBundle assets;

    void Awake()
    {
        Logger.LogInfo("Mod RedekCards został pomyślnie załadowany!");

        // 1. Ładujemy nasz AssetBundle z zasobów .dll
        // Nazwa "redekgb" musi być identyczna (i pisana małymi literami) jak ta w Unity.
        assets = AssetUtils.LoadAssetBundleFromResources("redekgb", typeof(RedekCardsPlugin).Assembly);

        // 2. Ładujemy prefab "ModCards" z AssetBundle,
        //    pobieramy z niego komponent CardHolder
        //    i wywołujemy funkcję RegisterCards()
        assets.LoadAsset<GameObject>("ModCards").GetComponent<CardHolder>().RegisterCards();
    }

    void Start()
    {
        // Start() jest wywoływany po Awake(), na razie zostawiamy puste
    }
}