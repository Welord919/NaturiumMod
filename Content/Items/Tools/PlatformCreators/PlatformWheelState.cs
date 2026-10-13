
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;


namespace NaturiumMod.Content.Items.Tools.PlatformCreators;

internal class PlatformWheelState : UIState
{
    internal const float WheelSize = 300f;
    internal const float CenterDiameter = 86f;
    internal const float InnerRadius = 48f;
    internal const float OuterRadius = 146f;
    internal const float LabelRadius = 97f;
    internal const int TextureSize = 300;
    internal const int SliceCount = 5;
    internal const float SliceAngle = 360f / SliceCount;

    private static Texture2D[,] _sliceTextures;
    private static Texture2D _safeCenterTexture;
    private static Texture2D _replaceCenterTexture;

    private UIElement _root;
    private UIElement _wheel;
    private PlatformWheelCenter _center;
    private readonly List<PlatformWheelSlice> _slices = new();

    private bool _replaceMode;
    private int _selectedCount = 25;

    private readonly int[] _counts = { 25, 50, 100, 200, 400 };

    // ------------------------------------------------------------
    // UI construction
    // ------------------------------------------------------------

    public override void OnInitialize()
    {
        if (Main.dedServ)
            return;

        _root = new UIElement
        {
            Left = StyleDimension.FromPixels(0f),
            Top = StyleDimension.FromPixels(0f),
            Width = StyleDimension.FromPixels(Main.screenWidth),
            Height = StyleDimension.FromPixels(Main.screenHeight)
        };

        // This element positions the wheel in the center of the screen.
        _wheel = new UIElement
        {
            Width = StyleDimension.FromPixels(WheelSize),
            Height = StyleDimension.FromPixels(WheelSize),
            HAlign = 0.5f,
            VAlign = 0.5f
        };
        _wheel.SetPadding(0f);

        _root.Append(_wheel);

        // Add the five slices first. Their drawing happens behind the
        // central Safe/Replace circle.
        for (int i = 0; i < _counts.Length; i++)
        {
            int capturedIndex = i;

            PlatformWheelSlice slice = new PlatformWheelSlice(
                capturedIndex,
                _counts[capturedIndex]
            )
            {
                Width = StyleDimension.FromPixels(WheelSize),
                Height = StyleDimension.FromPixels(WheelSize)
            };

            slice.SetPadding(0f);
            slice.OnLeftClick += (evt, element) =>
            Option_OnClick(_counts[capturedIndex]);

            _slices.Add(slice);
            _wheel.Append(slice);
        }

        // Append the center LAST so it draws above all five slices.
        _center = new PlatformWheelCenter
        {
            Left = StyleDimension.FromPixels(
                (WheelSize - CenterDiameter) / 2f),
            Top = StyleDimension.FromPixels(
                (WheelSize - CenterDiameter) / 2f),
            Width = StyleDimension.FromPixels(CenterDiameter),
            Height = StyleDimension.FromPixels(CenterDiameter)
        };

        _center.SetPadding(0f);
        _center.OnLeftClick += Center_OnClick;
        _wheel.Append(_center);

        Append(_root);
    }

    public void SetInitialState(bool replace, int currentCount)
    {
        _replaceMode = replace;
        _selectedCount = currentCount;

        if (_center != null)
            _center.ReplaceMode = _replaceMode;

        RefreshSelectedSlice();
    }

    private void RefreshSelectedSlice()
    {
        foreach (PlatformWheelSlice slice in _slices)
        {
            slice.IsSelected = slice.Count == _selectedCount;
        }
    }

    // ------------------------------------------------------------
    // UI updating
    // ------------------------------------------------------------

    public override void Update(GameTime gameTime)
    {
        if (_root != null)
        {
            _root.Width.Set(Main.screenWidth, 0f);
            _root.Height.Set(Main.screenHeight, 0f);
        }

        base.Update(gameTime);

        if (Main.dedServ || _wheel == null)
            return;

        // Stop clicks from interacting with the game underneath the wheel.
        CalculatedStyle dimensions = _wheel.GetDimensions();

        float centerX = dimensions.X + dimensions.Width / 2f;
        float centerY = dimensions.Y + dimensions.Height / 2f;

        float dx = Main.MouseScreen.X - centerX;
        float dy = Main.MouseScreen.Y - centerY;

        float mouseDistanceSquared = dx * dx + dy * dy;
        float blockingRadius = WheelSize / 2f + 8f;

        if (mouseDistanceSquared <= blockingRadius * blockingRadius)
            Main.LocalPlayer.mouseInterface = true;

        // Close the wheel when opening certain game menus or talking to NPCs.
        if (PlatformWheelSystem.Instance?.IsOpen == true &&
            (Main.ingameOptionsWindow || Main.LocalPlayer.talkNPC >= 0))
        {
            PlatformWheelSystem.Instance.ToggleOpen();
        }
    }

    // ------------------------------------------------------------
    // Button actions
    // ------------------------------------------------------------

    private void Center_OnClick(
        Terraria.UI.UIMouseEvent evt,
        UIElement listeningElement)
    {
        _replaceMode = !_replaceMode;

        if (_center != null)
            _center.ReplaceMode = _replaceMode;

        // Preserve the mode even if the menu closes before another option
        // is selected.
        PlatformCreatorFinal.ReplaceModeStatic = _replaceMode;

        SoundEngine.PlaySound(SoundID.MenuTick);
    }

    private void Option_OnClick(int chosenCount)
    {
        _selectedCount = chosenCount;

        PlatformCreatorFinal.SelectedCountStatic = chosenCount;
        PlatformCreatorFinal.ReplaceModeStatic = _replaceMode;

        RefreshSelectedSlice();

        SoundEngine.PlaySound(SoundID.MenuTick);
        PlatformWheelSystem.Instance?.ToggleOpen();
    }

    // ------------------------------------------------------------
    // Procedural texture management
    // ------------------------------------------------------------

    internal static void EnsureTextures()
    {
        if (Main.dedServ || _sliceTextures != null)
            return;

        _sliceTextures = new Texture2D[SliceCount, 3];

        try
        {
            for (int i = 0; i < SliceCount; i++)
            {
                for (int variant = 0; variant < 3; variant++)
                {
                    _sliceTextures[i, variant] =
                        CreateSliceTexture(i, variant);
                }
            }

            _safeCenterTexture = CreateCenterTexture(false);
            _replaceCenterTexture = CreateCenterTexture(true);
        }
        catch
        {
            DisposeTextures();
            throw;
        }
    }

    internal static Texture2D GetSliceTexture(int index, int variant)
    {
        return _sliceTextures?[index, variant];
    }

    internal static Texture2D GetCenterTexture(bool replaceMode)
    {
        return replaceMode
            ? _replaceCenterTexture
            : _safeCenterTexture;
    }

    internal static void DisposeTextures()
    {
        // Save references locally and clear static references first.
        Texture2D[,] oldSliceTextures = _sliceTextures;
        Texture2D oldSafeTexture = _safeCenterTexture;
        Texture2D oldReplaceTexture = _replaceCenterTexture;

        _sliceTextures = null;
        _safeCenterTexture = null;
        _replaceCenterTexture = null;

        // Dispose all slice textures.
        if (oldSliceTextures != null)
        {
            for (int i = 0; i < oldSliceTextures.GetLength(0); i++)
            {
                for (int j = 0; j < oldSliceTextures.GetLength(1); j++)
                {
                    oldSliceTextures[i, j]?.Dispose();
                }
            }
        }

        oldSafeTexture?.Dispose();
        oldReplaceTexture?.Dispose();
    }

    private static Texture2D CreateSliceTexture(int index, int variant)
    {
        Texture2D texture = new Texture2D(
            Main.graphics.GraphicsDevice,
            TextureSize,
            TextureSize,
            false,
            SurfaceFormat.Color
        );

        Color[] pixels = new Color[TextureSize * TextureSize];

        Color fillColor;
        Color borderColor;

        switch (variant)
        {
            case 1:
                // Selected option: subtle blue fill with a gold edge.
                fillColor = new Color(48, 86, 105, 245);
                borderColor = new Color(245, 197, 77, 255);
                break;

            case 2:
                // Hovered option: noticeably lighter, with a bright edge.
                fillColor = new Color(91, 105, 125, 250);
                borderColor = new Color(225, 238, 255, 255);
                break;

            default:
                fillColor = new Color(48, 54, 66, 240);
                borderColor = new Color(130, 142, 159, 245);
                break;
        }

        float center = TextureSize / 2f;
        float startAngle = -126f + index * SliceAngle;
        float endAngle = startAngle + SliceAngle;

        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                float dx = x + 0.5f - center;
                float dy = y + 0.5f - center;

                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance < InnerRadius || distance > OuterRadius)
                    continue;

                float angle = MathHelper.ToDegrees(
                    (float)Math.Atan2(dy, dx)
                );

                float relativeAngle = NormalizeAngle(angle - startAngle);

                if (relativeAngle > SliceAngle)
                    continue;

                bool isEdge =
                    distance <= InnerRadius + 2f ||
                    distance >= OuterRadius - 2f ||
                    relativeAngle <= 1.5f ||
                    relativeAngle >= SliceAngle - 1.5f;

                int pixelIndex = y * TextureSize + x;
                pixels[pixelIndex] = isEdge ? borderColor : fillColor;
            }
        }

        texture.SetData(pixels);
        return texture;
    }

    private static Texture2D CreateCenterTexture(bool replaceMode)
    {
        int size = (int)CenterDiameter;

        Texture2D texture = new Texture2D(
            Main.graphics.GraphicsDevice,
            size,
            size,
            false,
            SurfaceFormat.Color
        );

        Color[] pixels = new Color[size * size];

        float center = size / 2f;
        float radius = size / 2f - 1f;

        // Solid, fully opaque green or red circle.
        Color circleColor = replaceMode
            ? new Color(200, 75, 75, 255)   // Soft red
            : new Color(75, 170, 105, 255); // Soft green

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - center;
                float dy = y + 0.5f - center;

                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance <= radius)
                    pixels[y * size + x] = circleColor;
            }
        }

        texture.SetData(pixels);
        return texture;
    }

    private static float NormalizeAngle(float angle)
    {
        while (angle < 0f)
            angle += 360f;

        while (angle >= 360f)
            angle -= 360f;

        return angle;
    }
}

// ================================================================
// Individual pie-shaped platform option
// ================================================================

internal class PlatformWheelSlice : UIElement
{
    private readonly int _index;

    public int Count { get; }
    public bool IsSelected { get; set; }

    public PlatformWheelSlice(int index, int count)
    {
        _index = index;
        Count = count;
    }

    public override bool ContainsPoint(Vector2 point)
    {
        CalculatedStyle dimensions = GetDimensions();

        float centerX = dimensions.X + dimensions.Width / 2f;
        float centerY = dimensions.Y + dimensions.Height / 2f;

        float dx = point.X - centerX;
        float dy = point.Y - centerY;

        float distanceSquared = dx * dx + dy * dy;

        if (distanceSquared <
                PlatformWheelState.InnerRadius * PlatformWheelState.InnerRadius ||
            distanceSquared >
                PlatformWheelState.OuterRadius * PlatformWheelState.OuterRadius)
        {
            return false;
        }

        float angle = MathHelper.ToDegrees(
            (float)Math.Atan2(dy, dx)
        );

        float startAngle = -126f +
            _index * PlatformWheelState.SliceAngle;

        float relativeAngle = angle - startAngle;

        while (relativeAngle < 0f)
            relativeAngle += 360f;

        while (relativeAngle >= 360f)
            relativeAngle -= 360f;

        return relativeAngle <= PlatformWheelState.SliceAngle;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        PlatformWheelState.EnsureTextures();
        CalculatedStyle dimensions = GetDimensions();

        float centerX = dimensions.X + dimensions.Width / 2f;
        float centerY = dimensions.Y + dimensions.Height / 2f;

        bool hovering = IsMouseHovering;

        int textureVariant = hovering
            ? 2
            : IsSelected ? 1 : 0;

        float scale = hovering ? 1.07f : 1f;
        int drawSize = (int)Math.Round(
            PlatformWheelState.WheelSize * scale
        );

        Rectangle destination = new Rectangle(
            (int)Math.Round(centerX - drawSize / 2f),
            (int)Math.Round(centerY - drawSize / 2f),
            drawSize,
            drawSize
        );

        spriteBatch.Draw(
            PlatformWheelState.GetSliceTexture(_index, textureVariant),
            destination,
            Color.White
        );

        // Position the number with its slice so it grows slightly on hover.
        float angle = MathHelper.ToRadians(
            -90f + _index * PlatformWheelState.SliceAngle
        );

        float labelRadius = PlatformWheelState.LabelRadius * scale;

        Vector2 labelCenter = new Vector2(
            centerX + (float)Math.Cos(angle) * labelRadius,
            centerY + (float)Math.Sin(angle) * labelRadius
        );

        float textScale = hovering ? 1.05f : 0.95f;
        string label = Count.ToString();

        Vector2 textSize =
            FontAssets.MouseText.Value.MeasureString(label);

        Utils.DrawBorderString(
            spriteBatch,
            label,
            labelCenter - textSize / 2f,
            Color.White,
            textScale
        );

        if (hovering)
            Main.LocalPlayer.mouseInterface = true;
    }
}

// ================================================================
// Circular Safe / Replace center button
// ================================================================

internal class PlatformWheelCenter : UIElement
{
    public bool ReplaceMode { get; set; }

    public override bool ContainsPoint(Vector2 point)
    {
        CalculatedStyle dimensions = GetDimensions();

        float centerX = dimensions.X + dimensions.Width / 2f;
        float centerY = dimensions.Y + dimensions.Height / 2f;

        float dx = point.X - centerX;
        float dy = point.Y - centerY;

        float radius = PlatformWheelState.CenterDiameter / 2f;

        return dx * dx + dy * dy <= radius * radius;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        PlatformWheelState.EnsureTextures();

        CalculatedStyle dimensions = GetDimensions();

        Rectangle destination = new Rectangle(
            (int)Math.Round(dimensions.X),
            (int)Math.Round(dimensions.Y),
            (int)Math.Round(dimensions.Width),
            (int)Math.Round(dimensions.Height)
        );

        spriteBatch.Draw(
            PlatformWheelState.GetCenterTexture(ReplaceMode),
            destination,
            Color.White
        );

        string label = ReplaceMode ? "Replace" : "Safe";
        float textScale = ReplaceMode ? 0.78f : 0.95f;

        // Tint the text 50% toward its corresponding color.
        // The white component keeps it readable against the circle.
        Color textColor = ReplaceMode
            ? Color.Lerp(Color.White, new Color(255, 0, 0, 255), 0.5f)
            : Color.Lerp(Color.White, new Color(0, 255, 0, 255), 0.5f);

        Vector2 textSize = FontAssets.MouseText.Value.MeasureString(label);

        // Account for text scaling so its actual rendered bounds
        // are centered both horizontally and vertically.
        Vector2 scaledTextSize = textSize * textScale;

        Vector2 textPosition = new Vector2(
            dimensions.X + dimensions.Width / 2f - scaledTextSize.X / 2f,
            dimensions.Y + dimensions.Height / 2f - scaledTextSize.Y / 2f
        );

        Utils.DrawBorderString(
            spriteBatch,
            label,
            textPosition,
            textColor,
            textScale
        );

        if (IsMouseHovering)
            Main.LocalPlayer.mouseInterface = true;
    }
}
