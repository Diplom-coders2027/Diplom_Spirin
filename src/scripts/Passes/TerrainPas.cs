using Godot;
using System;

public class TerrainPass : IGenerationPass
{
    public void Execute(GenerateContext ctx)
    {
        int w = ctx.MapWidth, h = ctx.MapHeight;

        // ОДИН нативный вызов вместо 250 000
        var img = ctx.NoiseHeight.GetImage(w, h, false, false, true);
        var data = img.GetData();
        bool isL8 = img.GetFormat() == Image.Format.L8;

        for (int iy = 0; iy < h; iy++)
        {
            int row = iy * w;
            for (int ix = 0; ix < w; ix++)
            {
                float n = isL8
                    ? data[row + ix] / 127.5f - 1f
                    : img.GetPixel(ix, iy).R * 2f - 1f;

                ctx.HeightMap[row + ix] = n;
                var c = ctx.ToCoords(ix, iy);

                if      (n < -0.20f) ctx.Water.Add(c);
                else if (n < -0.10f) ctx.Sand.Add(c);
                else                 ctx.Grass.Add(c);
            }
        }
    }
}