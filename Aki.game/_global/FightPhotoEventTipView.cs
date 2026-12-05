using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoEventTipView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponentType
	{
		PatternTexture,
		NumberTexture,
		TipText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTexture_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<int, UTexture2D> container;

		public int key;

		public string path;

		public FightPhotoEventTipView _003C_003E4__this;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoEventTipView fightPhotoEventTipView = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num != 0)
				{
					Dictionary<int, UTexture2D> container = this.container;
					int key = this.key;
					CustomPromise<object> promise = new CustomPromise<object>();
					ResourceSystem.Instance.LoadAsync<UTexture2D>(path, (Action<UTexture2D, string>)((UTexture2D? texture, string _) =>
					{
						if (texture != null)
						{
							container[key] = texture;
						}
						promise.SetResult((object)null);
					}), (EResourceLoadPriority)100, fightPhotoEventTipView.MemoryTag);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CLoadTexture_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoEventTipView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoEventTipView fightPhotoEventTipView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < PatternTextureList.Length; i++)
					{
						int key = i;
						list.Add(fightPhotoEventTipView.LoadTexture(PatternTextureList[i], fightPhotoEventTipView.PatternTextureMap, key));
					}
					for (int j = 0; j < NumberTextureList.Length; j++)
					{
						int key2 = j;
						list.Add(fightPhotoEventTipView.LoadTexture(NumberTextureList[j], fightPhotoEventTipView.NumberTextureMap, key2));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly string[] PatternTextureList = new string[3] { "/Game/Aki/UI/UIResources/Common/Image/Com/Photo/T_BattlePhotoPatternNum01.T_BattlePhotoPatternNum01", "/Game/Aki/UI/UIResources/Common/Image/Com/Photo/T_BattlePhotoPatternNum02.T_BattlePhotoPatternNum02", "/Game/Aki/UI/UIResources/Common/Image/Com/Photo/T_BattlePhotoPatternNum03.T_BattlePhotoPatternNum03" };

	[StaticVariableRuleIgnore]
	private static readonly string[] NumberTextureList = new string[3] { "/Game/Aki/UI/UIResources/Common/Image/Com/Photo/T_BattlePhotoNum01.T_BattlePhotoNum01", "/Game/Aki/UI/UIResources/Common/Image/Com/Photo/T_BattlePhotoNum02.T_BattlePhotoNum02", "/Game/Aki/UI/UIResources/Common/Image/Com/Photo/T_BattlePhotoNum03.T_BattlePhotoNum03" };

	private const int DEFAULT_TIP_DURATION = 3;

	private readonly Dictionary<int, UTexture2D> PatternTextureMap = new Dictionary<int, UTexture2D>();

	private readonly Dictionary<int, UTexture2D> NumberTextureMap = new Dictionary<int, UTexture2D>();

	private float Duration;

	private float TickTime;

	private bool IsOverTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		IPromptParamHub promptParamHub = (IPromptParamHub)OpenParam;
		string text = promptParamHub.MainTextObj?.TextKey ?? "";
		if (!string.IsNullOrEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), text);
		}
		int tipType = Array.IndexOf(FightPhotoController.Instance.StepTextIdList, text);
		SetTipType(tipType);
		int num = 3;
		if (promptParamHub.Duration.HasValue && promptParamHub.Duration.Value != 0f)
		{
			num = (int)promptParamHub.Duration.Value;
		}
		else if (promptParamHub.TypeId != 0)
		{
			Nullable promptTypeInfo = GenericPromptConfig.Instance.GetPromptTypeInfo(promptParamHub.TypeId);
			if (promptTypeInfo.HasValue)
			{
				GenericPromptTypes value = promptTypeInfo.Value;
				num = value.Duration;
			}
		}
		Duration = num * TimeUtil.Instance.InverseMillisecond;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPreparePhotoScreenShot, (Delegate)new Action<bool>(OnPreparePhotoScreenShot));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPreparePhotoScreenShot, (Delegate)new Action<bool>(OnPreparePhotoScreenShot));
	}

	protected override void OnBeforeDestroy()
	{
		PatternTextureMap.Clear();
		NumberTextureMap.Clear();
	}

	protected override void OnTick(float delta)
	{
		if (!IsOverTime)
		{
			TickTime += delta;
			if (TickTime > Duration)
			{
				IsOverTime = true;
				CloseMe();
			}
		}
	}

	private void SetTipType(int tipType)
	{
		if (PatternTextureMap.TryGetValue(tipType, out UTexture2D value))
		{
			UUITexture? texture = GetTexture(0);
			if (texture != null)
			{
				((UUITextureBase)texture).SetTexture((UTexture)(object)value);
			}
			UUITexture? texture2 = GetTexture(0);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(true);
			}
		}
		else
		{
			UUITexture? texture3 = GetTexture(0);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(false);
			}
		}
		if (NumberTextureMap.TryGetValue(tipType, out UTexture2D value2))
		{
			UUITexture? texture4 = GetTexture(1);
			if (texture4 != null)
			{
				((UUITextureBase)texture4).SetTexture((UTexture)(object)value2);
			}
			UUITexture? texture5 = GetTexture(1);
			if (texture5 != null)
			{
				((UUIItem)texture5).SetUIActive(true);
			}
		}
		else
		{
			UUITexture? texture6 = GetTexture(1);
			if (texture6 != null)
			{
				((UUIItem)texture6).SetUIActive(false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadTexture_003Ed__18))]
	private UniTask LoadTexture(string path, Dictionary<int, UTexture2D> container, int key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTexture_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.container = container;
		obj.key = key;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTexture_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnPreparePhotoScreenShot(bool bShow)
	{
		if (IsShowOrShowing)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(bShow);
			}
		}
	}
}
