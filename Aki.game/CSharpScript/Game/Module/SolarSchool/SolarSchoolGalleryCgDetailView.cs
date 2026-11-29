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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryCgDetailView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int Texture = 1;

		public const int PreBtn = 2;

		public const int NextBtn = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGalleryCgDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGalleryCgDetailView solarSchoolGalleryCgDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolGalleryCgDetailView.CaptionItem = new SolarSchoolShortCaptionItem();
					UniTask val = solarSchoolGalleryCgDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryCgDetailView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				solarSchoolGalleryCgDetailView.CaptionItem.SetNavCallbacks(solarSchoolGalleryCgDetailView.CloseSelf, solarSchoolGalleryCgDetailView.CloseSelf);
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

	private SolarSchoolGalleryData? CurrentData;

	private int CurrentDataIndex = -1;

	private SolarSchoolActivityData? ActivityData;

	private List<SolarSchoolGalleryData> DataList = new List<SolarSchoolGalleryData>();

	private SolarSchoolShortCaptionItem? CaptionItem;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(PreBtnClick));
		num++;
		span2[num] = (3, new Action(NextBtnClick));
		BtnBindInfo = list2;
	}

	private void PreBtnClick()
	{
		int num = CurrentDataIndex - 1;
		if (num >= 0)
		{
			CurrentData = DataList[num];
			CurrentDataIndex = num;
			RefreshView();
			PlayOrReplaySequence("Switch_L");
		}
	}

	private void NextBtnClick()
	{
		int num = CurrentDataIndex + 1;
		if (num < DataList.Count)
		{
			CurrentData = DataList[num];
			CurrentDataIndex = num;
			RefreshView();
			PlayOrReplaySequence("Switch_R");
		}
	}

	public SolarSchoolGalleryCgDetailView(UiViewInfo info)
		: base(info)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		DataList = ActivityData.GetUnLockGalleryDataList(SolarSchoolGalleryType.Cg);
		int id = (int)OpenParam;
		CurrentDataIndex = DataList.FindIndex((SolarSchoolGalleryData data) => data.Config.Id == id);
		CurrentData = DataList[CurrentDataIndex];
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGallery config = CurrentData.Config;
		ActivityData.SetGalleryViewed(config.Id);
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		SetTextureByPath((playerGender == EPlayerGender.Male) ? config.DetailResourceMale : config.DetailResourceFemale, GetTexture(1));
		RefreshBtnState();
	}

	private void RefreshBtnState()
	{
		SetButtonUiActive(2, CurrentDataIndex > 0);
		SetButtonUiActive(3, CurrentDataIndex < DataList.Count - 1);
	}
}
