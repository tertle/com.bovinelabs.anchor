namespace BovineLabs.Anchor.Tests.Utility
{
    using BovineLabs.Anchor;
    using BovineLabs.Anchor.MVVM;
    using NUnit.Framework;
    using Unity.AppUI.UI;
    using UnityEngine.UIElements;

    public class VisualElementExtensionsTests
    {
        [Test]
        public void ReleaseResourcesRecursive_ClearsPressableCommandsBeforeRelease()
        {
            var command = new RelayCommand(static () => { });
            var root = new VisualElement();
            var button = new ActionButton();
            button.clickable.command = command;
            root.Add(button);

            root.ReleaseResourcesRecursive();

            Assert.IsTrue(root.resourcesReleased);
            Assert.IsTrue(button.resourcesReleased);
            Assert.IsNull(button.clickable.command);
            Assert.DoesNotThrow(command.NotifyCanExecuteChanged);
        }
    }
}
