using System;

namespace EventPlayground
{
    // ------- Custom EventArgs -------
    public class ColorEventArgs : EventArgs
    {
        public string SelectedColor { get; }

        public ColorEventArgs(string selectedColor)
        {
            SelectedColor = selectedColor;
        }
    }

    public class TextEventArgs : EventArgs
    {
        public string UpdatedText { get; }

        public TextEventArgs(string updatedText)
        {
            UpdatedText = updatedText;
        }
    }

    public class EventPublisher
    {
        // ------- Custom Delegates -------
        public delegate void ColorChangedEventHandler(object sender, ColorEventArgs e);
        public delegate void TextChangedEventHandler(object sender, TextEventArgs e);

        // ------- Events -------
        public event ColorChangedEventHandler? ColorChangedEvent;
        public event TextChangedEventHandler? TextChangedEvent;

        // ------- Methods to Raise Events -------
        public void RaiseColorChanged(string color)
        {
            ColorChangedEvent?.Invoke(this, new ColorEventArgs(color));
        }

        public void RaiseTextChanged(string text)
        {
            TextChangedEvent?.Invoke(this, new TextEventArgs(text));
        }
    }
}
