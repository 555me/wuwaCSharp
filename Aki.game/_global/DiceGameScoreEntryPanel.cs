using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal abstract class DiceGameScoreEntryPanel : UiPanelBase, IGridProxy<DiceGameScoreDisplayData>, IGridProxy
{
	private enum EComponents
	{
		BackgroundSprite,
		SourceLayout,
		SourceTemplate,
		ScoreGreenText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScoreEntryPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScoreEntryPanel diceGameScoreEntryPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIHorizontalLayout horizontalLayout = diceGameScoreEntryPanel.GetHorizontalLayout(1);
					AUIBaseActor gridActor = (AUIBaseActor)((UActorComponent)diceGameScoreEntryPanel.GetItem(2)).GetOwner();
					diceGameScoreEntryPanel.SourceLayout = new GenericLayout<DiceGameScoreSourceItem, DiceGameScoreSourceData>((UUILayoutBase)(object)horizontalLayout, () => new DiceGameScoreSourceItem(), gridActor);
					diceGameScoreEntryPanel.Clear();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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

	private GenericLayout<DiceGameScoreSourceItem, DiceGameScoreSourceData>? SourceLayout;

	public IScrollViewDelegate? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract UUITexture GetSourceIconTexture();

	public virtual void Refresh(DiceGameScoreDisplayData data, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		string amount = ((data.Score <= 0) ? data.Score.ToString() : $"+{data.Score}");
		RefreshScoreText(amount, data.DisplayStyle);
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(1f);
		}
		List<int> list = new List<int>(data.Faces.Count);
		foreach (int face in data.Faces)
		{
			if (face >= 1 && face <= 6)
			{
				list.Add(face);
			}
		}
		list.Sort();
		List<DiceGameScoreSourceData> list2 = new List<DiceGameScoreSourceData>(list.Count);
		foreach (int item in list)
		{
			list2.Add(new DiceGameScoreSourceData(item));
		}
		SourceLayout.GetRootUiItem().SetUIActive(list2.Count > 0);
		SourceLayout.RefreshByData(list2);
		RefreshSourceIcon(data);
	}

	protected virtual void RefreshScoreText(string amount, DiceGameScoreDisplayStyle displayStyle)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(amount, true);
		}
	}

	private void RefreshSourceIcon(DiceGameScoreDisplayData data)
	{
		string text = null;
		foreach (string sourceIcon in data.SourceIcons)
		{
			if (DiceGamePresentationConfig.IsValidAssetPath(sourceIcon))
			{
				text = sourceIcon;
				break;
			}
		}
		if (data.SourceIcons.Count > 1)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] entry has multiple source icons Count={data.SourceIcons.Count} Score={data.Score}", default(ReadOnlySpan<(string, object)>));
		}
		UUITexture sourceIconTexture = GetSourceIconTexture();
		((UUIItem)sourceIconTexture).SetUIActive(text != null);
		if (text != null)
		{
			SetTextureByPath(text, sourceIconTexture);
		}
	}

	public virtual void Clear()
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(0.35f);
		}
		SourceLayout.GetRootUiItem().SetUIActive(false);
		SourceLayout.RefreshByData(Array.Empty<DiceGameScoreSourceData>());
		((UUIItem)GetSourceIconTexture()).SetUIActive(false);
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(DiceGameScoreDisplayData data, int gridIndex)
	{
		return gridIndex;
	}
}
