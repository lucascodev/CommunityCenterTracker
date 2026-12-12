using CommunityCenterTracker.Presentation.Menus.Components;
using CommunityCenterTracker.Presentation.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace CommunityCenterTracker.Presentation.Menus;

public sealed class ChecklistMenu : IClickableMenu
{
    private const int PreferredWidth = 1040;
    private const int PreferredHeight = 760;
    private const int HorizontalMargin = 64;
    private const int VerticalMargin = 160;
    private const int BannerSpace = 40;
    private const int Padding = 32;
    private const int FooterHeight = 36;
    private const int ScrollGutter = 64;
    private const int CardSpacing = 12;
    private const int ArrowWidth = 44;
    private const int ArrowHeight = 48;

    private static readonly Rectangle UpArrowSourceRect = new(421, 459, 11, 12);
    private static readonly Rectangle DownArrowSourceRect = new(421, 472, 11, 12);

    private readonly ChecklistViewModel _viewModel;
    private readonly RoomTabsRenderer _tabsRenderer = new();
    private readonly BundleCardRenderer _cardRenderer = new(new ItemSlotRenderer());

    private IReadOnlyList<Rectangle> _tabBounds = Array.Empty<Rectangle>();
    private Rectangle _contentArea;
    private ClickableTextureComponent _upArrow = null!;
    private ClickableTextureComponent _downArrow = null!;
    private ItemSlotViewModel? _hoveredSlot;
    private int _selectedRoom;
    private int _firstVisibleCard;

    public ChecklistMenu(ChecklistViewModel viewModel)
    {
        _viewModel = viewModel;
        _selectedRoom = viewModel.DefaultRoomIndex;
        Reposition();
    }

    private IReadOnlyList<BundleCardViewModel> SelectedBundles =>
        _viewModel.Rooms.Count == 0 ? Array.Empty<BundleCardViewModel>() : _viewModel.Rooms[_selectedRoom].Bundles;

    private int MaxFirstVisibleCard
    {
        get
        {
            var bundles = SelectedBundles;
            var usedHeight = 0;

            for (var index = bundles.Count - 1; index >= 0; index--)
            {
                usedHeight += BundleCardRenderer.MeasureHeight(bundles[index], _contentArea.Width) + CardSpacing;
                if (usedHeight - CardSpacing > _contentArea.Height)
                    return Math.Min(index + 1, bundles.Count - 1);
            }

            return 0;
        }
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        base.receiveLeftClick(x, y, playSound);

        for (var index = 0; index < _tabBounds.Count; index++)
        {
            if (_tabBounds[index].Contains(x, y))
            {
                SelectRoom(index);
                return;
            }
        }

        if (_firstVisibleCard > 0 && _upArrow.containsPoint(x, y))
            ScrollBy(-1);
        else if (_firstVisibleCard < MaxFirstVisibleCard && _downArrow.containsPoint(x, y))
            ScrollBy(1);
    }

    public override void receiveScrollWheelAction(int direction) => ScrollBy(direction > 0 ? -1 : 1);

    public override void receiveKeyPress(Keys key)
    {
        switch (key)
        {
            case Keys.Up:
                ScrollBy(-1);
                return;
            case Keys.Down:
                ScrollBy(1);
                return;
            case Keys.Left:
                SelectRoom(_selectedRoom - 1);
                return;
            case Keys.Right:
                SelectRoom(_selectedRoom + 1);
                return;
            default:
                base.receiveKeyPress(key);
                return;
        }
    }

    public override void receiveGamePadButton(Buttons button)
    {
        switch (button)
        {
            case Buttons.LeftShoulder:
                SelectRoom(_selectedRoom - 1);
                return;
            case Buttons.RightShoulder:
                SelectRoom(_selectedRoom + 1);
                return;
            default:
                base.receiveGamePadButton(button);
                return;
        }
    }

    public override void performHoverAction(int x, int y)
    {
        base.performHoverAction(x, y);
        _upArrow.tryHover(x, y);
        _downArrow.tryHover(x, y);
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        Reposition();
        ScrollBy(0);
    }

    public override void draw(SpriteBatch b)
    {
        var mouse = new Point(Game1.getMouseX(), Game1.getMouseY());
        _hoveredSlot = null;

        DrawingPrimitives.FillRectangle(b, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.6f);
        drawTextureBox(b, xPositionOnScreen, yPositionOnScreen, width, height, Color.White);
        SpriteText.drawStringWithScrollCenteredAt(b, _viewModel.Title, xPositionOnScreen + width / 2, yPositionOnScreen - BannerSpace - 24);

        if (_viewModel.GlobalMessage is not null)
            DrawingPrimitives.DrawCenteredText(b, _viewModel.GlobalMessage, new Rectangle(xPositionOnScreen, yPositionOnScreen, width, height), Game1.textColor);
        else
            DrawRooms(b, mouse);

        base.draw(b);

        if (_hoveredSlot is not null)
            drawHoverText(b, _hoveredSlot.Description, Game1.smallFont, boldTitleText: _hoveredSlot.Title);

        drawMouse(b);
    }

    private void DrawRooms(SpriteBatch b, Point mouse)
    {
        _tabsRenderer.Draw(b, _viewModel.Rooms, _tabBounds, _selectedRoom, mouse);

        if (_viewModel.Rooms.Count > 0 && _viewModel.Rooms[_selectedRoom].IsComplete)
            DrawingPrimitives.DrawCenteredText(b, _viewModel.RoomCompleteMessage, _contentArea, Game1.textColor);
        else
            DrawBundleCards(b, mouse);

        DrawFooter(b);
    }

    private void DrawBundleCards(SpriteBatch b, Point mouse)
    {
        var bundles = SelectedBundles;
        var top = _contentArea.Y;

        for (var index = _firstVisibleCard; index < bundles.Count; index++)
        {
            var cardHeight = BundleCardRenderer.MeasureHeight(bundles[index], _contentArea.Width);
            if (index > _firstVisibleCard && top + cardHeight > _contentArea.Bottom)
                break;

            var cardBounds = new Rectangle(_contentArea.X, top, _contentArea.Width, cardHeight);
            _hoveredSlot ??= _cardRenderer.Draw(b, bundles[index], cardBounds, mouse);
            top += cardHeight + CardSpacing;
        }

        if (_firstVisibleCard > 0)
            _upArrow.draw(b);

        if (_firstVisibleCard < MaxFirstVisibleCard)
            _downArrow.draw(b);
    }

    private void DrawFooter(SpriteBatch b)
    {
        var position = new Vector2(xPositionOnScreen + Padding, yPositionOnScreen + height - Padding - FooterHeight + 8);
        Utility.drawTextWithShadow(b, _viewModel.FooterHint, Game1.smallFont, position, Game1.textColor * 0.6f);
    }

    private void SelectRoom(int index)
    {
        if (_viewModel.Rooms.Count == 0)
            return;

        var wrapped = (index % _viewModel.Rooms.Count + _viewModel.Rooms.Count) % _viewModel.Rooms.Count;
        if (wrapped == _selectedRoom)
            return;

        _selectedRoom = wrapped;
        _firstVisibleCard = 0;
        Game1.playSound("smallSelect");
    }

    private void ScrollBy(int step)
    {
        var next = Math.Clamp(_firstVisibleCard + step, 0, MaxFirstVisibleCard);
        if (next != _firstVisibleCard)
            Game1.playSound("shiny4");

        _firstVisibleCard = next;
    }

    private void Reposition()
    {
        var menuWidth = Math.Min(PreferredWidth, Game1.uiViewport.Width - HorizontalMargin);
        var menuHeight = Math.Min(PreferredHeight, Game1.uiViewport.Height - VerticalMargin);
        var origin = Utility.getTopLeftPositionForCenteringOnScreen(menuWidth, menuHeight);

        initialize((int)origin.X, (int)origin.Y + BannerSpace, menuWidth, menuHeight, showUpperRightCloseButton: true);

        var tabsArea = new Rectangle(xPositionOnScreen + Padding, yPositionOnScreen + Padding, width - Padding * 2, RoomTabsRenderer.TabHeight);
        _tabBounds = RoomTabsRenderer.Layout(_viewModel.Rooms.Count, tabsArea);

        var contentTop = tabsArea.Bottom + 16;
        _contentArea = new Rectangle(
            xPositionOnScreen + Padding,
            contentTop,
            width - Padding * 2 - ScrollGutter,
            yPositionOnScreen + height - Padding - FooterHeight - contentTop);

        var arrowX = _contentArea.Right + (ScrollGutter - ArrowWidth) / 2;
        _upArrow = new ClickableTextureComponent(new Rectangle(arrowX, _contentArea.Y, ArrowWidth, ArrowHeight), Game1.mouseCursors, UpArrowSourceRect, 4f);
        _downArrow = new ClickableTextureComponent(new Rectangle(arrowX, _contentArea.Bottom - ArrowHeight, ArrowWidth, ArrowHeight), Game1.mouseCursors, DownArrowSourceRect, 4f);
    }
}
