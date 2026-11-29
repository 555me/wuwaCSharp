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

public class SolarSchoolSummaryAttributePanel : UiPanelBase
{
	private class EComponents
	{
		public const int PnlAttrComplete = 0;

		public const int TxtRatioName = 1;

		public const int TxtRatio = 2;

		public const int TexEventAttrRadar = 3;

		public const int AttrItem01 = 4;

		public const int AttrItem02 = 5;

		public const int AttrItem03 = 6;

		public const int AttrItem04 = 7;

		public const int AttrItem05 = 8;

		public const int PanelPoint = 9;

		public const int ItemPointGoing = 10;

		public const int ItemPointSuccess = 11;

		public const int ItemPointFail = 12;

		public const int PnlResult = 13;

		public const int PnlMyAttr = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolSummaryAttributePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolSummaryAttributePanel solarSchoolSummaryAttributePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int[] attrItemComponents = solarSchoolSummaryAttributePanel.AttrItemComponents;
					foreach (int name in attrItemComponents)
					{
						SolarSchoolSummaryAttributeItem solarSchoolSummaryAttributeItem = new SolarSchoolSummaryAttributeItem();
						solarSchoolSummaryAttributePanel.AttrItems.Add(solarSchoolSummaryAttributeItem);
						list.Add(solarSchoolSummaryAttributeItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSummaryAttributePanel.GetItem(name)).GetOwner()));
					}
					list.Add(solarSchoolSummaryAttributePanel.NumberTool.InitCurve("SolarSchoolCurve_Map"));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayShowAnim_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolSummaryAttributePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolSummaryAttributePanel CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f8;
				}
				int num2 = SolarSchoolDefine.AttrsShowList.Length;
				if (CS_0024_003C_003E8__locals13.CurRadiiValues.Length == num2 && CS_0024_003C_003E8__locals13.PreRadiiValues.Length == num2)
				{
					CS_0024_003C_003E8__locals13.SetPreviousAttr(CS_0024_003C_003E8__locals13.PreRadiiValues);
					for (int i = 0; i < CS_0024_003C_003E8__locals13.AttrItems.Count; i++)
					{
						if (CS_0024_003C_003E8__locals13.CurRadiiValues[i] - CS_0024_003C_003E8__locals13.PreRadiiValues[i] > 0f)
						{
							CS_0024_003C_003E8__locals13.AttrItems[i].TryPlayValueShowSequence();
							CS_0024_003C_003E8__locals13.AttrItems[i].SetTextVisible(isVisible: true);
						}
					}
					UniTask val2 = CS_0024_003C_003E8__locals13.PlayRadarAnimAsync((float value) =>
					{
						CS_0024_003C_003E8__locals13.SetCurrentAttr(CS_0024_003C_003E8__locals13.ScaleRadii(CS_0024_003C_003E8__locals13.CurRadiiValues, value));
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShowAnim_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00f8;
				}
				goto end_IL_000e;
				IL_00f8:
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

	private const string AnimCurveSourceId = "SolarSchoolCurve_Map";

	private readonly int[] AttrItemComponents;

	private readonly List<SolarSchoolSummaryAttributeItem> AttrItems = new List<SolarSchoolSummaryAttributeItem>();

	private const float RadarExtraRatio = 0.15f;

	private readonly ScrollingNumberTool NumberTool = new ScrollingNumberTool();

	private UniTaskCompletionSource? RadarAnimPromise;

	private Action? StartAnimFinishCallBack;

	private float[] CurRadiiValues = Array.Empty<float>();

	private float[] PreRadiiValues = Array.Empty<float>();

	public SolarSchoolSummaryAttributePanel()
	{
		AttrItemComponents = new int[5] { 4, 5, 6, 7, 8 };
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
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
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetAttrChangeTuples(List<(ESolarSchoolSecondAttr, int)> attrTuples)
	{
		if (attrTuples.Count == SolarSchoolDefine.AttrsShowList.Length)
		{
			int[] attrList = SolarSchoolGamePlayModel.Instance.PlayerData.GetAttrList();
			int[] array = new int[attrTuples.Count];
			for (int i = 0; i < attrTuples.Count; i++)
			{
				array[i] = attrList[i] - attrTuples[i].Item2;
				AttrItems[i].RefreshAttr(attrTuples[i]);
			}
			float calcRadarDisplayMax = CalcRadarDisplayMax(attrTuples);
			CurRadiiValues = BuildAttrDisplayRadii(calcRadarDisplayMax, attrList);
			PreRadiiValues = BuildAttrDisplayRadii(calcRadarDisplayMax, array);
			SetPreviousAttr(PreRadiiValues);
			SetCurrentAttr(CurRadiiValues);
		}
	}

	private float[] BuildAttrDisplayRadii(float calcRadarDisplayMax, int[] attrValues)
	{
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		float[] array = new float[attrsShowList.Length];
		for (int i = 0; i < attrsShowList.Length; i++)
		{
			array[i] = ((calcRadarDisplayMax > 0f) ? Math.Clamp((float)attrValues[i] / calcRadarDisplayMax, 0f, 1f) : 0f);
		}
		return array;
	}

	private float CalcRadarDisplayMax(List<(ESolarSchoolSecondAttr, int)> attrTuples)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		float num = 0f;
		int num2 = 0;
		for (int i = 0; i < attrTuples.Count; i++)
		{
			ESolarSchoolSecondAttr item = attrTuples[i].Item1;
			int item2 = attrTuples[i].Item2;
			int attr = playerData.GetAttr(attrTuples[i].Item1);
			int val = attr - item2;
			int num3 = Math.Max(attr, val);
			num = Math.Max(num, num3);
			Nullable val2 = SolarSchoolConfig.Instance.TryGetAttrByType(activityId, (int)item);
			int val3 = num2;
			int val4;
			if (!val2.HasValue)
			{
				val4 = 0;
			}
			else
			{
				SolarSchoolAttr valueOrDefault = val2.GetValueOrDefault();
				val4 = valueOrDefault.MaxValue;
			}
			num2 = Math.Max(val3, val4);
		}
		float num4 = num * 1.15f;
		if (num2 <= 0)
		{
			return num4;
		}
		return Math.Min(num4, num2);
	}

	public void SetPreviousAttr(float[] radii)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(3);
		if (radii.Length == SolarSchoolDefine.AttrsShowList.Length)
		{
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA0"), radii[0]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA1"), radii[1]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA2"), radii[2]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA3"), radii[3]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioA4"), radii[4]);
			}
		}
	}

	public void SetCurrentAttr(float[] radii)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(3);
		if (radii.Length == SolarSchoolDefine.AttrsShowList.Length)
		{
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB0"), radii[0]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB1"), radii[1]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB2"), radii[2]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB3"), radii[3]);
			}
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(new FName("RatioB4"), radii[4]);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayShowAnim_003Ed__18))]
	public UniTask PlayShowAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayShowAnim_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayShowAnim_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetAttrItemsTextVisible(bool isVisible)
	{
		foreach (SolarSchoolSummaryAttributeItem attrItem in AttrItems)
		{
			attrItem.SetTextVisible(isVisible);
		}
	}

	private UniTask PlayRadarAnimAsync(Action<float> progressCallback)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource? radarAnimPromise = RadarAnimPromise;
		if (radarAnimPromise != null)
		{
			radarAnimPromise.TrySetResult();
		}
		UniTaskCompletionSource promise = new UniTaskCompletionSource();
		RadarAnimPromise = promise;
		NumberTool.Init(0f, 1f, progressCallback, 1000, () =>
		{
			if (RadarAnimPromise == promise)
			{
				RadarAnimPromise = null;
			}
			promise.TrySetResult();
		});
		NumberTool.StartScrolling();
		return promise.Task;
	}

	private float[] ScaleRadii(float[] target, float progress)
	{
		float[] array = new float[target.Length];
		for (int i = 0; i < target.Length; i++)
		{
			array[i] = target[i] * progress;
		}
		return array;
	}

	protected override void OnBeforeDestroy()
	{
		NumberTool.Clear();
	}
}
