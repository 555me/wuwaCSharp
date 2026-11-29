using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteCustomOptionPanel : CommonQteItemBase<CommonQteSelectOptionContext>
{
	private enum EChildType
	{
		OffsetPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteCustomOptionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteCustomOptionPanel commonQteCustomOptionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				}
				SCommonQte_SelectOption sCommonQte_SelectOption = CommonQteModel.Instance?.GetCommonQteConfig(commonQteCustomOptionPanel.PreloadQteId)?.BaseConfig?.SelectOptionConfig;
				if ((UnrealScriptStructProxy)(object)sCommonQte_SelectOption != (UnrealScriptStructProxy)null)
				{
					List<UniTask> list = new List<UniTask>();
					TArray<SCommonQteButton> uIConfigList = sCommonQte_SelectOption.UIConfigList;
					for (int i = 0; i < uIConfigList.Num(); i++)
					{
						SCommonQteButton config = uIConfigList.Get(i);
						CommonQteCustomOptionItem commonQteCustomOptionItem = new CommonQteCustomOptionItem();
						commonQteCustomOptionItem.Init(i, config, commonQteCustomOptionPanel);
						commonQteCustomOptionPanel.OptionItemList.Add(commonQteCustomOptionItem);
						list.Add(commonQteCustomOptionItem.CreateByResourceIdAsync(EQteItem.SingleClickItem.ToEnumString(), commonQteCustomOptionPanel.GetRootItem()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
				goto end_IL_000e;
				IL_0111:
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

	private int PreloadQteId;

	private readonly List<CommonQteCustomOptionItem> OptionItemList = new List<CommonQteCustomOptionItem>();

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	public override void SetPreloadQte(int qteId)
	{
		PreloadQteId = qteId;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		foreach (CommonQteCustomOptionItem optionItem in OptionItemList)
		{
			optionItem.Destroy();
		}
		OptionItemList.Clear();
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteSelectOptionContext;
	}

	public override void SetQteContext(CommonQteContextBase context)
	{
		if (!(context is CommonQteSelectOptionContext commonQteContext))
		{
			return;
		}
		QteHandle = context.HandleId;
		CommonQteContext = commonQteContext;
		foreach (CommonQteCustomOptionItem optionItem in OptionItemList)
		{
			optionItem.SetQteContext(context);
		}
		SetQteActive(context);
		PlayQteStart();
	}

	protected override void OnPlayQteStart()
	{
		IsQteStart = true;
		IsQteInteractive = true;
		SetUiActive(visibility: true);
		foreach (CommonQteCustomOptionItem optionItem in OptionItemList)
		{
			optionItem.PlayQteStart();
		}
	}

	protected override void OnHandleQteEnd()
	{
		foreach (CommonQteCustomOptionItem item in new List<CommonQteCustomOptionItem>(OptionItemList))
		{
			item.PlayQteEnd();
		}
	}

	public void OnOptionItemPlayEnded(CommonQteCustomOptionItem optionItem)
	{
		int num = OptionItemList.IndexOf(optionItem);
		if (num != -1)
		{
			OptionItemList.RemoveAt(num);
		}
		if (OptionItemList.Count == 0)
		{
			Destroy();
		}
	}

	protected override void OnTickQteItem(float delta)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!CommonQteContext.IsPermanent)
		{
			float num = CommonQteContext?.GetRemainingTimeProgress() ?? 1f;
			foreach (CommonQteCustomOptionItem optionItem in OptionItemList)
			{
				optionItem.SetProgress(Number.op_Implicit(num));
			}
		}
		CommonQteModel instance = CommonQteModel.Instance;
		if (instance == null || !instance.IsRefreshMode)
		{
			return;
		}
		foreach (CommonQteCustomOptionItem optionItem2 in OptionItemList)
		{
			optionItem2.RefreshUiOffset();
		}
		if (IsAttaching)
		{
			Reattach(CommonQteContext);
		}
	}

	protected override bool IsUseBaseAction()
	{
		return false;
	}
}
