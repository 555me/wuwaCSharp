using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRefineAttributePanel : UiPanelBase
{
	private enum EComponent
	{
		TextTips,
		ItemMainNow,
		ItemMainNew,
		ItemSubNow,
		ItemSubNew
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineAttributePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineAttributePanel visionRefineAttributePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineAttributePanel.ItemMainNew = new AttributeSelectItem();
					visionRefineAttributePanel.ItemMainNow = new PhantomTipsAttributeItem();
					visionRefineAttributePanel.ItemSubNow = new PhantomTipsAttributeItem();
					visionRefineAttributePanel.ItemSubNew = new PhantomTipsAttributeItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						visionRefineAttributePanel.ItemMainNew.CreateThenShowByActorAsync(((UActorComponent)visionRefineAttributePanel.GetButton(2)).GetOwner()),
						visionRefineAttributePanel.ItemMainNow.CreateThenShowByActorAsync(((UActorComponent)visionRefineAttributePanel.GetItem(1)).GetOwner()),
						visionRefineAttributePanel.ItemSubNow.CreateThenShowByActorAsync(((UActorComponent)visionRefineAttributePanel.GetItem(3)).GetOwner()),
						visionRefineAttributePanel.ItemSubNew.CreateThenShowByActorAsync(((UActorComponent)visionRefineAttributePanel.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PhantomTipsAttributeItem? ItemMainNow;

	private PhantomTipsAttributeItem? ItemSubNow;

	private PhantomTipsAttributeItem? ItemSubNew;

	private AttributeSelectItem? ItemMainNew;

	private Action? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickMainNew)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshItemNow(AttrListScrollData[] dataList)
	{
		if (dataList.Length < 2)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)76, "声骸属性少于2", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AttrListScrollData attributeData = dataList[0];
		AttrListScrollData attributeData2 = dataList[1];
		ItemMainNow.RefreshUi(attributeData);
		ItemSubNow.RefreshUi(attributeData2);
		ItemSubNew.RefreshUi(attributeData2);
	}

	public void RefreshItemSwitch(IRefineAttrItemData? data)
	{
		ItemMainNew.RefreshUi(data);
	}

	public void BindClickCallBack(Action callback)
	{
		OnClickCallBack = callback;
	}

	private void OnClickMainNew()
	{
		if (OnClickCallBack != null)
		{
			OnClickCallBack();
		}
	}
}
