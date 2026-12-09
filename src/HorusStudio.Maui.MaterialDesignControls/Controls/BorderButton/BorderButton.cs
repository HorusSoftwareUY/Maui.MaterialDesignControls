using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Behaviors;

namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// A <see cref="Border">Border</see> that reacts to touch events like a button.
    /// </summary>
    internal class BorderButton : Border, ITouchableView
    {
        #region Attributes

        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;

        #endregion Attributes

        #region Bindable properties

        /// <summary>
        /// The backing store for the <see cref="Command">Command</see> bindable property.
        /// </summary>
        public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(BorderButton), propertyChanged:
            (bindable, _, _) =>
            {
                var self = (BorderButton)bindable;
                self.UpdateTouchBehavior();
            });

        /// <summary>
        /// The backing store for the <see cref="CommandParameter">CommandParameter</see> bindable property.
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(BorderButton));

        /// <summary>
        /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
        /// </summary>
        public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(BorderButton), defaultValueCreator: DefaultTouchAnimationType);

        /// <summary>
        /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
        /// </summary>
        public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(BorderButton));

        #endregion Bindable properties

        #region Properties

        /// <summary>
        /// Gets or sets the command to invoke when the border button is tapped.
        /// The command runs only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>; it doesn't change <see cref="VisualElement.IsEnabled">IsEnabled</see>.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        /// <remarks>
        /// The command runs when the finger is lifted inside the border button without scrolling. It doesn't run when the touch is cancelled.
        /// <para>The border button reacts to touches only when this command or a touch event handler (<see cref="Clicked">Clicked</see>, <see cref="Pressed">Pressed</see>, <see cref="Released">Released</see> or <see cref="Touch">Touch</see>) is set.</para>
        /// <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>
        /// </remarks>
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        /// <summary>
        /// Gets or sets the parameter to pass to the <see cref="Command">Command</see> property.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public object CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        /// <summary>
        /// Gets or sets the animation to be executed when the border button is touched.
        /// The animation runs when the border button is pressed and reverts when it's released.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialAnimation.TouchAnimationType">MaterialAnimation.TouchAnimationType</see> (<see cref="TouchAnimationTypes.Fade">TouchAnimationTypes.Fade</see> unless configured)
        /// </default>
        public TouchAnimationTypes TouchAnimationType
        {
            get => (TouchAnimationTypes)GetValue(TouchAnimationTypeProperty);
            set => SetValue(TouchAnimationTypeProperty, value);
        }

        /// <summary>
        /// Gets or sets a custom animation to be executed when the border button is touched.
        /// When set, it overrides <see cref="TouchAnimationType">TouchAnimationType</see>.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ITouchAnimation TouchAnimation
        {
            get => (ITouchAnimation)GetValue(TouchAnimationProperty);
            set => SetValue(TouchAnimationProperty, value);
        }

        #endregion Properties

        #region Events

        private EventHandler? _clicked;
        private EventHandler? _pressed;
        private EventHandler? _released;
        private EventHandler<TouchEventArgs>? _touch;
        private readonly object _objectLock = new();

        /// <summary>
        /// Occurs when the border button is tapped: the finger is lifted inside the border button without scrolling.
        /// It's raised after <see cref="Command">Command</see> runs, together with <see cref="Released">Released</see>.
        /// </summary>
        public event EventHandler Clicked
        {
            add
            {
                lock (_objectLock)
                {
                    _clicked += value;
                    UpdateTouchBehavior();
                }
            }
            remove
            {
                lock (_objectLock)
                {
                    _clicked -= value;
                    UpdateTouchBehavior();
                }
            }
        }

        /// <summary>
        /// Occurs when the border button is pressed.
        /// </summary>
        public event EventHandler Pressed
        {
            add
            {
                lock (_objectLock)
                {
                    _pressed += value;
                    UpdateTouchBehavior();
                }
            }
            remove
            {
                lock (_objectLock)
                {
                    _pressed -= value;
                    UpdateTouchBehavior();
                }
            }
        }

        /// <summary>
        /// Occurs when the border button is released: the finger is lifted inside the border button without scrolling.
        /// It's raised after <see cref="Command">Command</see> runs, together with <see cref="Clicked">Clicked</see>. A cancelled touch doesn't raise it.
        /// </summary>
        public event EventHandler Released
        {
            add
            {
                lock (_objectLock)
                {
                    _released += value;
                    UpdateTouchBehavior();
                }
            }
            remove
            {
                lock (_objectLock)
                {
                    _released -= value;
                    UpdateTouchBehavior();
                }
            }
        }
        
        /// <summary>
        /// Occurs when the border button is touched: pressed, released, cancelled or ignored.
        /// </summary>
        public event EventHandler<TouchEventArgs>? Touch
        {
            add
            {
                lock (_objectLock)
                {
                    _touch += value;
                    UpdateTouchBehavior();
                }
            }
            remove
            {
                lock (_objectLock)
                {
                    _touch -= value;
                    UpdateTouchBehavior();
                }
            }
        }

        #endregion Events

        #region ITouchable

        /// <inheritdoc />
        public void OnTouch(TouchEventType gestureType)
        {
            Utils.Logger.Debug($"Gesture: {gestureType}");

            // Animate before the IsEnabled check: a control disabled while pressed must still come back from the
            // press animation. The manager skips the press animation when disabled, and a release without a press
            // does nothing.
            TouchAnimationManager.Animate(this, gestureType);
            if (!IsEnabled) return;
            
            _touch?.Invoke(this, new TouchEventArgs(gestureType));

            switch (gestureType)
            {
                case TouchEventType.Pressed:
                    _pressed?.Invoke(this, EventArgs.Empty);
                    break;

                case TouchEventType.Released:
                    if (Command != null && Command.CanExecute(CommandParameter))
                    {
                        Command.Execute(CommandParameter);
                    }
                    // Released and Clicked are independent events: subscribing to one must not silence the other.
                    _released?.Invoke(this, EventArgs.Empty);
                    _clicked?.Invoke(this, EventArgs.Empty);

                    break;
            }
        }

        #endregion ITouchable

        #region Methods

        private void UpdateTouchBehavior()
        {
            var touchBehavior = Behaviors.FirstOrDefault(b => b is TouchBehavior) as TouchBehavior;

            if (Command != null || _clicked != null || _pressed != null || _released != null || _touch != null)
            {
                if (touchBehavior == null)
                {
                    Behaviors.Add(new TouchBehavior());
                }
            }
            else if (touchBehavior != null)
            {
                Behaviors.Remove(touchBehavior);
            }
        }

        #endregion Methods
    }
}