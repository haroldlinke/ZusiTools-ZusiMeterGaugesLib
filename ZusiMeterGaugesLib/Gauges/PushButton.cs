using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ZusiMeterGaugesLib.Gauges
{
    public class PushedChangedEventArgs : EventArgs
    {
        public bool Pushed { get; private set; }

        public PushedChangedEventArgs(bool pushed)
        {
            Pushed = pushed;
        }
    }

    public delegate void PushedChangedEventHandler(object sender, PushedChangedEventArgs e);

    public class PushButton : ContentControl
    {
        //---------------------------------------------------------------------
        private static readonly DependencyPropertyKey _keyPushed = DependencyProperty.RegisterReadOnly(
            "Pushed",
            typeof(bool),
            typeof(PushButton),
            new PropertyMetadata(false));
        public static readonly DependencyProperty PushedProperty = _keyPushed.DependencyProperty;
        public bool Pushed
        {
            get { return (bool)GetValue(PushedProperty); }
            private set { SetValue(_keyPushed, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty InscriptionProperty = DependencyProperty.Register(
            "Inscription",
            typeof(string),
            typeof(PushButton),
            new PropertyMetadata(null));
        public string Inscription
        {
            get { return (string)GetValue(InscriptionProperty); }
            set { SetValue(InscriptionProperty, value); }
        }

        //---------------------------------------------------------------------
        public static readonly DependencyProperty IsLitProperty = DependencyProperty.Register(
            "IsLit",
            typeof(bool),
            typeof(PushButton),
            new PropertyMetadata(false));
        public bool IsLit
        {
            get { return (bool)GetValue(IsLitProperty); }
            set { SetValue(IsLitProperty, value); }
        }

        public event PushedChangedEventHandler PushedChanged;

        //---------------------------------------------------------------------
        static PushButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PushButton), new FrameworkPropertyMetadata(typeof(PushButton)));
        }

        //---------------------------------------------------------------------
        public PushButton()
        {
            MouseLeftButtonDown += PushButton_MouseLeftButtonDown;
            MouseLeftButtonUp += PushButton_MouseLeftButtonUp;
        }

        //---------------------------------------------------------------------
        protected virtual void OnPushedChanged(bool pushed)
        {
            PushedChanged?.Invoke(this, new PushedChangedEventArgs(pushed));
        }

        //---------------------------------------------------------------------
        private void PushButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Pushed = false;
            OnPushedChanged(false);
        }

        //---------------------------------------------------------------------
        private void PushButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Pushed = true;
            OnPushedChanged(true);
        }
    }
}
