using DevAssistant.Models;

namespace DevAssistant.Views
{
    public class MessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? UserTemplate { get; set; }
        public DataTemplate? AiTemplate { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if (item is ChatMessage msg)
                return msg.IsUser ? UserTemplate! : AiTemplate!;

            return AiTemplate!;
        }
    }
}
