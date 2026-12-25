using Godot;
using System;
using System.Collections.Generic;

public class TreesPass : IGenerationPass
{  private readonly float _threshold;    // порог начала леса (-1..1)
    private readonly float _maxDensity;   // макс. плотность в центре рощи

    public TreesPass(float threshold = 0.25f, float maxDensity = 0.65f)
    {
        _threshold = threshold;
        _maxDensity = maxDensity;
    }

    public void Execute(GenerateContext ctx)
    {
        // Карта «лесных зон» одним вызовом
        var img = ctx.NoiseTr.GetImage(ctx.MapWidth, ctx.MapHeight, false, false, false);
        var data = img.GetData();
        bool isL8 = img.GetFormat() == Image.Format.L8;

        var rng = new RandomNumberGenerator { Seed = (ulong)ctx.seed + 1 };
        var occupied = new HashSet<Vector2I>();


        foreach (var c in ctx.Grass)
        {
            int idx = ctx.Index(c.X, c.Y);

            // 1. Проверяем, что мы внутри лесной зоны
            float cluster = isL8
                ? data[idx] / 127.5f - 1f
                : img.GetPixel(c.X + ctx.HalfWidth, c.Y + ctx.HalfHeight).R * 2f - 1f;

            if (cluster < _threshold) continue;

            // 3. Плотность растёт к центру рощи, спадает к краям
            float edge = Mathf.Clamp((cluster - _threshold) / 0.35f, 0f, 1f);
            float chance = _maxDensity * edge;

            if (rng.Randf() > chance) continue;

            
            ctx.Trees.Add(c);
            occupied.Add(c);
        }
    }
}
