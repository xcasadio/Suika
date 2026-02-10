using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Genere des textures et sprites proceduraux pour l'UI.
/// Palette inspiree des jeux Suika (couleurs chaudes, fruits).
/// </summary>
public static class ProceduralUI
{
    // Palette Suika
    public static readonly Color WarmOrange = new Color(1.00f, 0.60f, 0.20f);
    public static readonly Color WarmPeach = new Color(1.00f, 0.82f, 0.60f);
    public static readonly Color SoftCream = new Color(1.00f, 0.95f, 0.88f);
    public static readonly Color WatermelonGreen = new Color(0.30f, 0.75f, 0.40f);
    public static readonly Color WatermelonRed = new Color(0.93f, 0.25f, 0.30f);
    public static readonly Color SoftPink = new Color(1.00f, 0.70f, 0.75f);
    public static readonly Color ButtonBlue = new Color(0.35f, 0.55f, 0.85f);
    public static readonly Color DeepBrown = new Color(0.40f, 0.25f, 0.15f);
    public static readonly Color DarkOverlay = new Color(0f, 0f, 0f, 0.65f);

    // Couleurs fruits decoratifs
    public static readonly Color[] FruitColors = {
        WatermelonRed,
        WatermelonGreen,
        WarmOrange,
        SoftPink,
        new Color(0.95f, 0.85f, 0.15f), // citron
        new Color(0.60f, 0.30f, 0.65f), // raisin
        new Color(1.00f, 0.50f, 0.30f), // abricot
        new Color(0.35f, 0.70f, 0.30f), // pomme verte
    };

    private static Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();

    // --- GRADIENT ---

    public static Sprite CreateGradientSprite(int width, int height, Color topColor, Color bottomColor)
    {
        string key = $"grad_{width}_{height}_{topColor}_{bottomColor}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            float t = (float)y / (height - 1);
            Color c = Color.Lerp(bottomColor, topColor, t);
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = c;
        }
        tex.SetPixels(pixels);
        tex.Apply();

        var sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    // --- ROUNDED RECT ---

    public static Sprite CreateRoundedRectSprite(int width, int height, int radius, Color fillColor)
    {
        string key = $"rrect_{width}_{height}_{radius}_{fillColor}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color[width * height];
        Color transparent = new Color(0, 0, 0, 0);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Trouver le coin le plus proche
                float cx = x < radius ? radius : (x >= width - radius ? width - radius - 1 : x);
                float cy = y < radius ? radius : (y >= height - radius ? height - radius - 1 : y);

                if (x < radius || x >= width - radius || y < radius || y >= height - radius)
                {
                    float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (dist > radius + 0.5f)
                        pixels[y * width + x] = transparent;
                    else if (dist > radius - 0.5f)
                    {
                        // Antialiasing
                        float alpha = 1f - (dist - (radius - 0.5f));
                        Color c = fillColor;
                        c.a *= alpha;
                        pixels[y * width + x] = c;
                    }
                    else
                        pixels[y * width + x] = fillColor;
                }
                else
                {
                    pixels[y * width + x] = fillColor;
                }
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        var sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    // --- CIRCLE ---

    public static Sprite CreateCircleSprite(int diameter, Color color)
    {
        string key = $"circle_{diameter}_{color}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(diameter, diameter, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color[diameter * diameter];
        float center = (diameter - 1) / 2f;
        float radius = center;

        for (int y = 0; y < diameter; y++)
        {
            for (int x = 0; x < diameter; x++)
            {
                float dist = Mathf.Sqrt((x - center) * (x - center) + (y - center) * (y - center));
                if (dist > radius + 0.5f)
                    pixels[y * diameter + x] = new Color(0, 0, 0, 0);
                else if (dist > radius - 0.5f)
                {
                    float alpha = 1f - (dist - (radius - 0.5f));
                    Color c = color;
                    c.a *= alpha;
                    pixels[y * diameter + x] = c;
                }
                else
                    pixels[y * diameter + x] = color;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        var sprite = Sprite.Create(tex, new Rect(0, 0, diameter, diameter), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    // --- ICONS ---

    public static Sprite CreatePauseIconSprite(int size, Color color)
    {
        string key = $"pause_{size}_{color}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        var pixels = new Color[size * size];

        // Deux barres verticales
        int barW = Mathf.Max(size / 8, 2);
        int barH = size / 2;
        int gapHalf = Mathf.Max(size / 10, 2);
        int centerX = size / 2;
        int startY = size / 4;

        FillRect(pixels, size, centerX - gapHalf - barW, startY, barW, barH, color);
        FillRect(pixels, size, centerX + gapHalf, startY, barW, barH, color);

        tex.SetPixels(pixels);
        tex.Apply();
        var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    public static Sprite CreatePlayIconSprite(int size, Color color)
    {
        string key = $"play_{size}_{color}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        var pixels = new Color[size * size];

        // Triangle pointant a droite
        Vector2 a = new Vector2(size * 0.28f, size * 0.20f);
        Vector2 b = new Vector2(size * 0.28f, size * 0.80f);
        Vector2 c = new Vector2(size * 0.78f, size * 0.50f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                if (PointInTriangle(new Vector2(x, y), a, b, c))
                    pixels[y * size + x] = color;

        tex.SetPixels(pixels);
        tex.Apply();
        var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    public static Sprite CreateRetryIconSprite(int size, Color color)
    {
        string key = $"retry_{size}_{color}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        var pixels = new Color[size * size];

        float cx = size / 2f;
        float cy = size / 2f;
        float outerR = size * 0.38f;
        float innerR = size * 0.26f;

        // Arc de 300 degres (de 30 a 330 degres)
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist >= innerR && dist <= outerR)
                {
                    float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                    if (angle < 0) angle += 360f;

                    // Arc de 50 a 350 degres (300 deg d'arc)
                    if (angle >= 50f && angle <= 350f)
                        pixels[y * size + x] = color;
                }
            }
        }

        // Fleche au bout de l'arc (a ~50 deg)
        float arrowAngle = 50f * Mathf.Deg2Rad;
        float arrowCx = cx + Mathf.Cos(arrowAngle) * (outerR + innerR) * 0.5f;
        float arrowCy = cy + Mathf.Sin(arrowAngle) * (outerR + innerR) * 0.5f;

        Vector2 tip = new Vector2(arrowCx + size * 0.08f, arrowCy - size * 0.08f);
        Vector2 wing1 = new Vector2(arrowCx - size * 0.05f, arrowCy - size * 0.10f);
        Vector2 wing2 = new Vector2(arrowCx + size * 0.02f, arrowCy + size * 0.08f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                if (PointInTriangle(new Vector2(x, y), tip, wing1, wing2))
                    pixels[y * size + x] = color;

        tex.SetPixels(pixels);
        tex.Apply();
        var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    public static Sprite CreateHomeIconSprite(int size, Color color)
    {
        string key = $"home_{size}_{color}";
        if (_spriteCache.TryGetValue(key, out var cached)) return cached;

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        var pixels = new Color[size * size];

        // Toit (triangle)
        Vector2 roofLeft = new Vector2(size * 0.12f, size * 0.48f);
        Vector2 roofRight = new Vector2(size * 0.88f, size * 0.48f);
        Vector2 roofTop = new Vector2(size * 0.50f, size * 0.85f);

        // Corps (rectangle)
        int bodyL = Mathf.RoundToInt(size * 0.22f);
        int bodyR = Mathf.RoundToInt(size * 0.78f);
        int bodyBot = Mathf.RoundToInt(size * 0.12f);
        int bodyTop = Mathf.RoundToInt(size * 0.50f);

        // Porte (rectangle centre)
        int doorL = Mathf.RoundToInt(size * 0.40f);
        int doorR = Mathf.RoundToInt(size * 0.60f);
        int doorBot = Mathf.RoundToInt(size * 0.12f);
        int doorTop = Mathf.RoundToInt(size * 0.38f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool inRoof = PointInTriangle(new Vector2(x, y), roofLeft, roofRight, roofTop);
                bool inBody = x >= bodyL && x <= bodyR && y >= bodyBot && y <= bodyTop;
                bool inDoor = x >= doorL && x <= doorR && y >= doorBot && y <= doorTop;

                if (inRoof || (inBody && !inDoor))
                    pixels[y * size + x] = color;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        _spriteCache[key] = sprite;
        return sprite;
    }

    // --- HELPERS ---

    private static void FillRect(Color[] pixels, int texWidth, int x, int y, int w, int h, Color color)
    {
        for (int dy = 0; dy < h; dy++)
        {
            for (int dx = 0; dx < w; dx++)
            {
                int px = x + dx;
                int py = y + dy;
                if (px >= 0 && px < texWidth && py >= 0 && py < texWidth)
                    pixels[py * texWidth + px] = color;
            }
        }
    }

    private static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Sign(p, a, b);
        float d2 = Sign(p, b, c);
        float d3 = Sign(p, c, a);
        bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
        bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);
        return !(hasNeg && hasPos);
    }

    private static float Sign(Vector2 p1, Vector2 p2, Vector2 p3)
    {
        return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
    }
}
