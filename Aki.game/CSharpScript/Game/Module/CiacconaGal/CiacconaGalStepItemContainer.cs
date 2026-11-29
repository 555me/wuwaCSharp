using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepItemContainer : GridProxyAbstract<CiacconaGalStepData>
{
	private class EComponentDefine
	{
		public const int ChosenItem = 0;

		public const int TextItem = 1;

		public const int SubEndingItem = 2;

		public const int ChoiceListItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepItemContainer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalStepItemContainer ciacconaGalStepItemContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					ciacconaGalStepItemContainer.ChosenItem = new CiacconaGalStepChosenItem();
					list.Add(ciacconaGalStepItemContainer.ChosenItem.CreateByActorAsync(((UActorComponent)ciacconaGalStepItemContainer.GetItem(0)).GetOwner()));
					ciacconaGalStepItemContainer.TextItem = new CiacconaGalStepTextItem();
					list.Add(ciacconaGalStepItemContainer.TextItem.CreateByActorAsync(((UActorComponent)ciacconaGalStepItemContainer.GetItem(1)).GetOwner()));
					ciacconaGalStepItemContainer.SubEndingItem = new CiacconaGalStepSubEndingItem();
					list.Add(ciacconaGalStepItemContainer.SubEndingItem.CreateByActorAsync(((UActorComponent)ciacconaGalStepItemContainer.GetItem(2)).GetOwner()));
					ciacconaGalStepItemContainer.ChoiceListItem = new CiacconaGalStepChoiceList();
					list.Add(ciacconaGalStepItemContainer.ChoiceListItem.CreateByActorAsync(((UActorComponent)ciacconaGalStepItemContainer.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private CiacconaGalStepChosenItem? ChosenItem;

	private CiacconaGalStepTextItem? TextItem;

	private CiacconaGalStepSubEndingItem? SubEndingItem;

	private CiacconaGalStepChoiceList? ChoiceListItem;

	private CiacconaGalStepData? StepData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	public override void Refresh(CiacconaGalStepData data, bool isSelected, int gridIndex)
	{
		StepData = data;
		ChosenItem.SetActive(ShouldShowChosenItem());
		TextItem.SetActive(ShouldShowTextItem());
		SubEndingItem.SetActive(ShouldShowSubEndingItem());
		ChoiceListItem.SetActive(ShouldShowChoiceListItem());
		if (ShouldShowChosenItem())
		{
			CiacconaGalChoiceData choiceDataById = CiacconaGalModel.Instance.GetChoiceDataById(data.ChosenId);
			ChosenItem.Refresh(choiceDataById);
		}
		if (ShouldShowTextItem())
		{
			TextItem.Refresh(data);
		}
		if (ShouldShowSubEndingItem())
		{
			CiacconaGalSubEndingData subEndingDataById = CiacconaGalModel.Instance.GetSubEndingDataById(data.SubEndingId);
			SubEndingItem.Refresh(subEndingDataById);
			bool flag = CiacconaGalController.Instance.GalPlayer.GetCurState() == ECiacconaGalPlayerState.SubEnding;
			SubEndingItem.GetRootItem().SetAlpha((float)(flag ? 1 : 0));
			if (flag)
			{
				SubEndingItem.PlayStart();
			}
		}
		if (ShouldShowChoiceListItem())
		{
			ChoiceListItem.Refresh(data);
		}
	}

	private bool ShouldShowChosenItem()
	{
		if (StepData.Type == ECiacconaGalStepType.Choice)
		{
			return StepData.Id != CiacconaGalController.Instance.GalPlayer.CurHandlingStepId;
		}
		return false;
	}

	private bool ShouldShowTextItem()
	{
		return StepData.HasText;
	}

	private bool ShouldShowSubEndingItem()
	{
		return StepData.Type == ECiacconaGalStepType.End;
	}

	private bool ShouldShowChoiceListItem()
	{
		ECiacconaGalPlayerState curState = CiacconaGalController.Instance.GalPlayer.GetCurState();
		if (StepData.Type == ECiacconaGalStepType.Choice && StepData.Id == CiacconaGalController.Instance.GalPlayer.CurHandlingStepId)
		{
			if (curState != ECiacconaGalPlayerState.Choosing)
			{
				return curState == ECiacconaGalPlayerState.ChoiceProtecting;
			}
			return true;
		}
		return false;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "ChoicesSelect" && StepData.ChoiceIds.Length > 1 && ShouldShowChoiceListItem())
		{
			UUIItem item = GetItem(3);
			return new UUIItem[2] { item, item };
		}
		if (text == "FirstChoice" && ShouldShowChoiceListItem())
		{
			return ChoiceListItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
