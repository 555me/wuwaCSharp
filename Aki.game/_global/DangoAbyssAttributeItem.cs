using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssAttributeItem : UiPanelBase
{
	private enum EAttributeItemComponent
	{
		AttributeIcon,
		AttributeName,
		AttributeValue
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequence_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssAttributeItem _003C_003E4__this;

		public string name;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssAttributeItem dangoAbyssAttributeItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				CustomPromise<bool> stopPromise = new CustomPromise<bool>();
				if (dangoAbyssAttributeItem.Sequence != null)
				{
					UniTask val2 = dangoAbyssAttributeItem.Sequence.PlaySequenceAsync(name, stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequence_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				end_IL_000e:;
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

	public LevelSequencePlayer? Sequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public void Initialize(UUIItem uiItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateByActorAsync(((UActorComponent)uiItem).GetOwner()));
	}

	protected override void OnStart()
	{
		Sequence = new LevelSequencePlayer(RootItem);
	}

	public void Refresh(DangoAbyssDefine.EquipViewAttributeData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		AttrListScrollData attribute = data.Attribute;
		PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attribute.Id).Value;
		GetText(1).ShowTextNew(value.Name);
		SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
		double propRatioValue = TipsDataTool.GetPropRatioValue(attribute.AddValue, attribute.IsRatio);
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(attribute.Id, propRatioValue, attribute.IsRatio);
		GetText(2).SetText(formatAttributeValueString, true);
		SetUiActive(visibility: true);
		if (data.IsChange)
		{
			UniTaskExtensions.Forget(PlaySequence("Change"));
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySequence_003Ed__6))]
	public UniTask PlaySequence(string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequence_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequence_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
