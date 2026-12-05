using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoPlayerTabView : UiTabViewBase
{
	private class EComponent
	{
		public const int Root = 0;

		public const int TexRoleBg = 1;

		public const int TxtTitle = 2;

		public const int TxtDay = 3;

		public const int TxtIdentity = 4;

		public const int TexRole = 5;

		public const int PnlItemLayout = 6;

		public const int PnlPopularity = 7;

		public const int PnlAttrTemplate = 8;

		public const int PnlFactionFirst = 9;

		public const int PnlFactionSecond = 10;

		public const int PnlGradesFirst = 11;

		public const int PnlGradesSecond = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolInfoPlayerTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolInfoPlayerTabView solarSchoolInfoPlayerTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolInfoPlayerTabView.PopularityItem = new SolarSchoolInfoPopularityItem();
					List<UniTask> list = new List<UniTask> { solarSchoolInfoPlayerTabView.PopularityItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoPlayerTabView.GetItem(7)).GetOwner()) };
					for (int i = 9; i <= 10; i++)
					{
						SolarSchoolInfoFactionItem solarSchoolInfoFactionItem = new SolarSchoolInfoFactionItem();
						solarSchoolInfoPlayerTabView.FactionItems.Add(solarSchoolInfoFactionItem);
						list.Add(solarSchoolInfoFactionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoPlayerTabView.GetItem(i)).GetOwner()));
					}
					for (int j = 11; j <= 12; j++)
					{
						SolarSchoolInfoGradesItem solarSchoolInfoGradesItem = new SolarSchoolInfoGradesItem();
						solarSchoolInfoPlayerTabView.GradesItems.Add(solarSchoolInfoGradesItem);
						list.Add(solarSchoolInfoGradesItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoPlayerTabView.GetItem(j)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private const int GradesGeneralSlot = 0;

	private const int GradesArtSlot = 1;

	private readonly List<SolarSchoolInfoAttrData> AttrDataList = new List<SolarSchoolInfoAttrData>();

	private readonly List<SolarSchoolInfoFactionItem> FactionItems = new List<SolarSchoolInfoFactionItem>();

	private readonly List<SolarSchoolInfoGradesItem> GradesItems = new List<SolarSchoolInfoGradesItem>();

	private GenericLayout<SolarSchoolInfoAttrItem, SolarSchoolInfoAttrData>? AttrLayout;

	private SolarSchoolInfoPopularityItem? PopularityItem;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIGridLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIGridLayout? gridLayout = GetGridLayout(6);
		Func<SolarSchoolInfoAttrItem> gridProxyCreateFunction = () => new SolarSchoolInfoAttrItem();
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		AttrLayout = new GenericLayout<SolarSchoolInfoAttrItem, SolarSchoolInfoAttrData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolAttrChanged, (Delegate)new Action<ESolarSchoolSecondAttr>(OnAttrChanged));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		RefreshPlayerInfo();
		UiViewSequence?.PlaySequence("Switch");
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (attr == ESolarSchoolSecondAttr.Popularity)
		{
			RefreshPopularity();
		}
		else
		{
			RefreshAttributes();
		}
	}

	private void RefreshPlayerInfo()
	{
		RefreshIdentity();
		RefreshAttributes();
		RefreshPopularity();
		RefreshFactions();
		RefreshGrades();
	}

	private void RefreshIdentity()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(PlayerInfoModel.Instance.GetPlayerName() ?? string.Empty, true);
		}
		int id = ((SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? 101 : 102);
		Nullable role = SolarSchoolConfig.Instance.GetRole(id);
		if (role.HasValue)
		{
			SolarSchoolRole value = role.Value;
			SetTextureByPath(value.FrameHeadIcon, GetTexture(1));
			value = role.Value;
			SetTextureByPath(value.Spine, GetTexture(5));
		}
	}

	private void RefreshAttributes()
	{
		AttrDataList.Clear();
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		foreach (ESolarSchoolSecondAttr attr in attrsShowList)
		{
			AttrDataList.Add(SolarSchoolInfoAttrDisplay.Build(attr));
		}
		AttrLayout?.RefreshByData(AttrDataList);
	}

	private void RefreshPopularity()
	{
		PopularityItem?.Refresh(SolarSchoolInfoAttrDisplay.Build(ESolarSchoolSecondAttr.Popularity));
	}

	private void RefreshFactions()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolInfluence[] array = new ESolarSchoolInfluence[2]
		{
			ESolarSchoolInfluence.StudentCouncil,
			ESolarSchoolInfluence.LeagueOfSocieties
		};
		for (int i = 0; i < FactionItems.Count; i++)
		{
			UUIItem? item = GetItem(9 + i);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			ESolarSchoolInfluence influence = ((i < array.Length) ? array[i] : ESolarSchoolInfluence.None);
			int influenceLevel = SolarSchoolGamePlayModel.Instance.PlayerData.GetInfluenceLevel(influence);
			SolarSchoolInfoFactionItem solarSchoolInfoFactionItem = FactionItems[i];
			Nullable influence2 = SolarSchoolConfig.Instance.GetInfluence(influence);
			object iconPath;
			if (!influence2.HasValue)
			{
				iconPath = null;
			}
			else
			{
				SolarSchoolInfluence valueOrDefault = influence2.GetValueOrDefault();
				iconPath = valueOrDefault.Icon;
			}
			solarSchoolInfoFactionItem.Refresh(new SolarSchoolInfoFactionData(influence, influenceLevel, (string?)iconPath));
		}
	}

	private void RefreshGrades()
	{
		GradesItems[0].Refresh(BuildGradesData(ESolarSchoolExamType.General));
		GradesItems[1].Refresh(BuildGradesData(ESolarSchoolExamType.Art));
	}

	private SolarSchoolInfoGradesData BuildGradesData(ESolarSchoolExamType examType)
	{
		if (!SolarSchoolGamePlayModel.Instance.PlayerData.TryGetLatestExamResult(examType, out SolarSchoolExamResult result))
		{
			return new SolarSchoolInfoGradesData(examType, hasResult: false, 0, 0, null, null);
		}
		if (!result.IsPublished)
		{
			return new SolarSchoolInfoGradesData(examType, hasResult: false, 0, 0, null, null);
		}
		return new SolarSchoolInfoGradesData(examType, hasResult: true, result.Score, result.Rank, GetRankTextId(examType), result.GetRankIcon());
	}

	private string? GetRankTextId(ESolarSchoolExamType examType)
	{
		return examType switch
		{
			ESolarSchoolExamType.General => "SolarSchool_StudentIdRank_General", 
			ESolarSchoolExamType.Art => "SolarSchool_StudentIdRank_Art", 
			_ => null, 
		};
	}
}
