namespace HorusStudio.Maui.MaterialDesignControls
{
	class CustomActivityIndicator : ContentView
	{
        #region Attributes and Properties

        private CustomActivityIndicatorDrawable? _circularProgressBarDrawable;

        private GraphicsView? _graphicsView;

        private ActivityIndicator? _activityIndicator;

        private const string CircularAnimationName = "CircularAnimation";

        private const int CircleAnimationMinimumProgress = 12;

        private const int CircleAnimationMaximumProgress = 96;

        #endregion Attributes and Properties

        #region Bindable properties

        public static readonly BindableProperty ProgressProperty = BindableProperty.Create(nameof(Progress), typeof(int), typeof(CustomActivityIndicator), propertyChanged: (bindable, o, n) =>
        {
            if (bindable is CustomActivityIndicator self)
            {
                if (n is int newProgress && (o == null || (o is int oldProgress && !oldProgress.Equals(newProgress))))
                {
                    if (self._circularProgressBarDrawable != null)
                    {
                        self._circularProgressBarDrawable.Progress = newProgress;
                        self._graphicsView?.Invalidate();
                    }
                }
            }
        });

        public static readonly BindableProperty ThicknessProperty = BindableProperty.Create(nameof(Thickness), typeof(int), typeof(CustomActivityIndicator), propertyChanged: (bindable, o, n) =>
        {
            if (bindable is CustomActivityIndicator self)
            {
                if (n is int newThickness && (o == null || (o is int oldThickness && !oldThickness.Equals(newThickness))))
                {
                    if (self._circularProgressBarDrawable != null)
                    {
                        self._circularProgressBarDrawable.Thickness = newThickness;
                        self._graphicsView?.Invalidate();
                    }
                }
            }
        });

        public static readonly BindableProperty IndicatorColorProperty = BindableProperty.Create(nameof(IndicatorColor), typeof(Color), typeof(CustomActivityIndicator), propertyChanged: (bindable, o, n) =>
        {
            if (bindable is CustomActivityIndicator self)
            {
                if (n is Color newIndicatorColor && (o == null || (o is Color oldIndicatorColor && !oldIndicatorColor.Equals(newIndicatorColor))))
                {
                    if (self._activityIndicator != null)
                    {
                        self._activityIndicator.Color = newIndicatorColor;
                    }
                    else if (self._circularProgressBarDrawable != null)
                    {
                        self._circularProgressBarDrawable.IndicatorColor = newIndicatorColor;
                        self._graphicsView?.Invalidate();
                    }
                }
            }
        });

        public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(nameof(TrackColor), typeof(Color), typeof(CustomActivityIndicator), propertyChanged: (bindable, o, n) =>
        {
            if (bindable is CustomActivityIndicator self)
            {
                if (n is Color newTrackColor && (o == null || (o is Color oldTrackColor && !oldTrackColor.Equals(newTrackColor))))
                {
                    if (self._circularProgressBarDrawable != null)
                    {
                        self._circularProgressBarDrawable.TrackColor = newTrackColor;
                        self._graphicsView?.Invalidate();
                    }
                }
            }
        });

        public static readonly BindableProperty SizeProperty = BindableProperty.Create(nameof(Size), typeof(int), typeof(CustomActivityIndicator), propertyChanged: (bindable, o, n) =>
        {
            if (bindable is CustomActivityIndicator self)
            {
                if (n is int newSize && (o == null || (o is int oldSize && !oldSize.Equals(newSize))))
                {
                    self.HeightRequest = newSize;
                    self.WidthRequest = newSize;

                    if (self._circularProgressBarDrawable != null)
                    {
                        self._circularProgressBarDrawable.Size = newSize;
                        self._graphicsView?.Invalidate();
                    }
                }
            }
        });

        public static readonly BindableProperty IsRunningProperty = BindableProperty.Create(nameof(IsRunning), typeof(bool), typeof(CustomActivityIndicator), propertyChanged: (bindable, o, n) =>
        {
            if (bindable is CustomActivityIndicator self)
            {
                if (n is bool newIsRunning && (o == null || (o is bool oldIsRunning && !oldIsRunning.Equals(newIsRunning))))
                {
                    if (self._activityIndicator != null)
                    {
                        self._activityIndicator.IsRunning = newIsRunning;
                    }
                    else if (self._circularProgressBarDrawable != null)
                    {
                        // Handle custom circular animation
                        if (newIsRunning)
                        {
                            self.StartCustomCircleAnimation();
                        }
                        else
                        {
                            self.AbortAnimation(CircularAnimationName + self.Id);
                        }
                    }
                }
            }
        });

        #endregion Bindable properties

        #region Properties

        public int Progress
        {
            get => (int)GetValue(ProgressProperty);
            set => SetValue(ProgressProperty, value);
        }

        public int Thickness
        {
            get => (int)GetValue(ThicknessProperty);
            set => SetValue(ThicknessProperty, value);
        }

        public Color IndicatorColor
        {
            get => (Color)GetValue(IndicatorColorProperty);
            set => SetValue(IndicatorColorProperty, value);
        }

        public Color TrackColor
        {
            get => (Color)GetValue(TrackColorProperty);
            set => SetValue(TrackColorProperty, value);
        }

        public int Size
        {
            get => (int)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public bool IsRunning
        {
            get => (bool)GetValue(IsRunningProperty);
            set => SetValue(IsRunningProperty, value);
        }

        #endregion Properties

        #region Constructors

        public CustomActivityIndicator()
        {
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                _activityIndicator = new ActivityIndicator()
                {
                    Color = IndicatorColor,
                    IsRunning = true
                };
                Content = _activityIndicator;
            }
            else
            {
                _circularProgressBarDrawable = new CustomActivityIndicatorDrawable
                {
                    Progress = Progress,
                    Size = Size,
                    Thickness = Thickness,
                    IndicatorColor = IndicatorColor,
                    TrackColor = TrackColor
                };
                _graphicsView = new GraphicsView
                {
                    Drawable = _circularProgressBarDrawable
                };
                Content = _graphicsView;
            }
        }

        #endregion Constructors

        #region Methods

        private void StartCustomCircleAnimation()
        {
            Progress = CircleAnimationMinimumProgress;
            CustomCircleAnimationA();
        }

        private void ContinueCircleAnimation(bool cancelled, Action next)
        {
            // Each half of the animation starts the other one when it finishes. An aborted animation (stopped or
            // replaced by a restart) must not start the next half.
            if (cancelled || !IsRunning)
            {
                return;
            }

            try
            {
                next();
            }
            catch (ObjectDisposedException)
            {
                // The window closed while the indicator was spinning: MAUI disposed its services and committing the
                // next half threw from the animation ticker, crashing the app (seen when quitting on Mac Catalyst).
                // There is nothing left to animate.
            }
        }

        private void CustomCircleAnimationA()
        {
            var animationManager = Application.Current?.Handler?.MauiContext?.Services.GetService<Microsoft.Maui.Animations.IAnimationManager>();
            if (animationManager is null) return;
            
            var mainAnimation = new Animation();
            mainAnimation.Add(0, 1, new Animation(v =>
            {
                Rotation = v;
            }, 0, 360, Easing.SinIn));
            mainAnimation.Add(0, 1, new Animation(v =>
            {
                Progress = (int)v;
            }, CircleAnimationMinimumProgress, CircleAnimationMaximumProgress, Easing.SinIn));
            mainAnimation.Commit(this, CircularAnimationName + Id, 16, 1000, Easing.Linear,
            (_, cancelled) => ContinueCircleAnimation(cancelled, CustomCircleAnimationB),
            () => false);
        }

        private void CustomCircleAnimationB()
        {
            var animationManager = Application.Current?.Handler?.MauiContext?.Services.GetService<Microsoft.Maui.Animations.IAnimationManager>();
            if (animationManager is null) return;
            
            var mainAnimation = new Animation();
            mainAnimation.Add(0, 1, new Animation(v =>
            {
                Rotation = v;
            }, 0, 360, Easing.SinOut));
            mainAnimation.Add(0, 1, new Animation(v =>
            {
                Progress = (int)v;
            }, CircleAnimationMaximumProgress, CircleAnimationMinimumProgress, Easing.SinOut));
            mainAnimation.Commit(this, CircularAnimationName + Id, 16, 1000, Easing.Linear,
            (_, cancelled) => ContinueCircleAnimation(cancelled, CustomCircleAnimationA),
            () => false);
        }

        #endregion Methods
    }
}