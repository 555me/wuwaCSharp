using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

internal class DartsOpponentDetailPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsOpponentDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsOpponentDetailPanel dartsOpponentDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					EOpponentDetailComponent[] array = new EOpponentDetailComponent[3]
					{
						EOpponentDetailComponent.Mode301,
						EOpponentDetailComponent.Mode501,
						EOpponentDetailComponent.Mode701
					};
					foreach (EOpponentDetailComponent name in array)
					{
						DartsModeItem dartsModeItem = new DartsModeItem
						{
							SelectCallback = dartsOpponentDetailPanel.SelectCallback
						};
						dartsOpponentDetailPanel.ModeItems.Add(dartsModeItem);
						list.Add(dartsModeItem.CreateThenShowByActorAsync(((UActorComponent)dartsOpponentDetailPanel.GetItem((int)name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private string UnknowTextId = "Dart_Unknow";

	private readonly List<DartsModeItem> ModeItems = new List<DartsModeItem>();

	public Action<EDartsMode>? SelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(DartsOpponentDisplayData? opponent, IReadOnlyList<DartsModeDisplayData> modes, EDartsMode selectedMode)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (opponent == null)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), opponent.NameTextId);
		if (!opponent.IsIdentityHidden && !string.IsNullOrEmpty(opponent.LevelTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), opponent.LevelTextId);
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
		if (!string.IsNullOrEmpty(opponent.IconPath))
		{
			SetTextureByPath(opponent.IconPath, GetTexture(2));
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			bool isIdentityHidden = opponent.IsIdentityHidden;
			Nullable val = ColorUtils.ColorBlack;
			((UUIItem)texture).SetChangeColor(isIdentityHidden, ref val);
		}
		DartsModeDisplayData dartsModeDisplayData = NoLinq.FirstOrDefault<DartsModeDisplayData>((IEnumerable<DartsModeDisplayData>)modes, (Func<DartsModeDisplayData, bool>)((DartsModeDisplayData mode) => mode.Mode == selectedMode));
		string textStringId = (opponent.IsIdentityHidden ? UnknowTextId : dartsModeDisplayData?.SkillDescriptionTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), textStringId);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		if (horizontalLayout != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
		}
		EDartsMode[] modeValues = new EDartsMode[3]
		{
			EDartsMode.M301,
			EDartsMode.M501,
			EDartsMode.M701
		};
		int index;
		for (index = 0; index < modeValues.Length; index++)
		{
			ModeItems[index].Refresh(NoLinq.FirstOrDefault<DartsModeDisplayData>((IEnumerable<DartsModeDisplayData>)modes, (Func<DartsModeDisplayData, bool>)((DartsModeDisplayData mode) => mode.Mode == modeValues[index])), selectedMode);
		}
	}

	public void SetModeListActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}
}
