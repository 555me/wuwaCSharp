using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlMoveRotateComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlMoveRotateComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		bool flag = DangobrawlHotKeyComponentBase.InputPlatform != EInputPlatform.Mobile;
		bool isDragging = DangobrawlHotKeyComponentBase.IsDragging;
		bool flag2 = DangobrawlHotKeyComponentBase.CurrentHovered != null && DangobrawlHotKeyComponentBase.FsmSourceUid.HasValue && DangobrawlHotKeyComponentBase.CurrentHovered.Id == DangobrawlHotKeyComponentBase.FsmSourceUid;
		if (flag)
		{
			return isDragging | flag2;
		}
		return false;
	}

	protected override void OnRelease(HotKeyMap config)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int targetUid = DangobrawlHotKeyComponentBase.DraggingUid ?? DangobrawlHotKeyComponentBase.FsmSourceUid ?? (-1);
		DangoBrawlOperationDispatcher? dispatcher = DangobrawlHotKeyComponentBase.Dispatcher;
		if (dispatcher != null)
		{
			UniTaskExtensions.Forget<bool>(dispatcher.Execute(EDangoBrawlOptionType.Rotate, targetUid));
		}
		EventSystem.Instance.Emit(EEventName.OnDangobrawlMoveRotateHotKeyNotify);
	}
}
