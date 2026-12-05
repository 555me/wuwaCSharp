using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlReplaceComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlReplaceComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		bool flag = DangobrawlHotKeyComponentBase.InputPlatform == EInputPlatform.Pc;
		bool isHolding = DangobrawlHotKeyComponentBase.IsHolding;
		bool flag2 = DangobrawlHotKeyComponentBase.Dispatcher?.CanExecute(EDangoBrawlOptionType.Confim, DangobrawlHotKeyComponentBase.FsmSourceUid ?? (-1)) ?? false;
		bool flag3 = DangobrawlHotKeyComponentBase.CurrentHovered != null && DangobrawlHotKeyComponentBase.FsmSourceUid.HasValue && DangobrawlHotKeyComponentBase.CurrentHovered.Id == DangobrawlHotKeyComponentBase.FsmSourceUid;
		return flag & isHolding & flag2 & flag3;
	}

	protected override void OnRelease(HotKeyMap config)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlOperationDispatcher? dispatcher = DangobrawlHotKeyComponentBase.Dispatcher;
		if (dispatcher != null)
		{
			UniTaskExtensions.Forget<bool>(dispatcher.Execute(EDangoBrawlOptionType.Confim, DangobrawlHotKeyComponentBase.FsmSourceUid ?? (-1)));
		}
		EventSystem.Instance.Emit(EEventName.OnDangobrawlReplaceHotKeyNotify);
	}
}
