using DinoBonipelago.Archipelago;
using DinoBonipelago.CopyPastas;
using DinoMuseum.Crates;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace DinoBonipelago.Added;

public class TrackingUI : GuiBuilder
{
    public Window Window;
    public int Page;
    public int MaxPages;
    public int MaxCrates;
    public Label[] Labels = new Label[5];
    public Dictionary<string, GameObject> Bodies = [];

    protected override void InitGUI()
    {
        Window = new Window(0, 300, 155, 200, "Crates");
        KeyRegistry.TryAddKey(KeyCode.LeftArrow, Key.LeftArrow, NavPrev);
        KeyRegistry.TryAddKey(KeyCode.UpArrow, Key.UpArrow, NavPrev);
        KeyRegistry.TryAddKey(KeyCode.RightArrow, Key.RightArrow, NavNext);
        KeyRegistry.TryAddKey(KeyCode.DownArrow, Key.DownArrow, NavNext);

        MaxCrates = BoneClient.CratePathToCrate.Count;
        MaxPages = (int)Math.Ceiling(MaxCrates / 5f);
        for (var i = 0; i < Labels.Length; i++)
        {
            var i1 = i;
            Labels[i] = new Label(
                new TextRef(() =>
                    {
                        var crate = 5 * Page + i1 + 1;
                        return crate > MaxCrates ? "" : $"Crate {crate}";
                    }
                ), 30
            );
            Window.AddChild(Labels[i]);
        }

        Window.AddChild(new Label("Use arrow keys for Nav", 25));
    }

    protected override void OnGUI()
    {
        if (BoneClient.Client is null) return;
        if (!BoneClient.Client.IsConnected) return;
        
        for (var i = 0; i < Labels.Length; i++)
        {
            var crate = 5 * Page + i + 1;
            if (crate > MaxCrates) break;
            var name = $"Crate {crate}";

            if (!Bodies.TryGetValue(name, out var body) || body is null)
            {
                Regrab();
                return;
            }

            Labels[i].SetColor(
                body.activeSelf ? (ItemHandler.CratesUnlocked.Contains(name) ? Color.green : Color.red)
                    : Color.gray
            );
        }

        Window.Render();
    }

    public void Regrab()
    {
        Bodies = Object.FindObjectsByType<CrateBody>().ToDictionary(
            b => BoneClient.CratePathToCrate[Inspector.GetGameObjectPath(b.gameObject.GetParent())], b => b.gameObject
        );
    }

    public void NavPrev()
    {
        Page--;
        if (Page < 0) Page = MaxPages - 1;
    }

    public void NavNext()
    {
        Page++;
        Page %= MaxPages;
    }
}