using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteRingQteItem : UiPanelBase
{
	private class EQteComponents
	{
		public const int QteItem = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerateAreaWithTexture_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteRingQteItem _003C_003E4__this;

		public int startIndex;

		public int areaSize;

		public EFishingAreaType areaType;

		public int continuousIndex;

		private FishingQteRingQteSingleItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteRingQteItem fishingQteRingQteItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					if (fishingQteRingQteItem.CachedTexture.Count > 0)
					{
						_003Citem_003E5__2 = fishingQteRingQteItem.CachedTexture[fishingQteRingQteItem.CachedTexture.Count - 1];
						fishingQteRingQteItem.CachedTexture.RemoveAt(fishingQteRingQteItem.CachedTexture.Count - 1);
						goto IL_00f0;
					}
					_003Citem_003E5__2 = new FishingQteRingQteSingleItem();
					UUIItem val = LguiUtil.Instance.CopyItem(fishingQteRingQteItem.TextureRing, (USceneComponent?)(object)fishingQteRingQteItem.RootItem);
					UniTask val2 = _003Citem_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGenerateAreaWithTexture_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto IL_00f0;
				IL_00f0:
				int num2 = FishingQteDefine.fixedCellIndex(startIndex);
				int endCellIndex = FishingQteDefine.fixedCellIndex(num2 + areaSize - 1);
				int num3 = (num2 - 1) * 10;
				_003Citem_003E5__2.SetRotation(-num3);
				_003Citem_003E5__2.SetFill((float)areaSize / 36f);
				_003Citem_003E5__2.SetType(areaType);
				switch (areaType)
				{
				case EFishingAreaType.QteArea:
					fishingQteRingQteItem.RingInfo.AddQteArea(continuousIndex, num2, endCellIndex);
					fishingQteRingQteItem.QteAreaTextures[continuousIndex] = _003Citem_003E5__2;
					break;
				case EFishingAreaType.PerfectArea:
					fishingQteRingQteItem.RingInfo.AddPerfectArea(continuousIndex, num2, endCellIndex);
					fishingQteRingQteItem.PerfectAreaTextures[continuousIndex] = _003Citem_003E5__2;
					_003Citem_003E5__2.GetRootItem().SetAsLastHierarchy();
					break;
				}
				_003Citem_003E5__2.SetUiActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CGenerateQteArea_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteRingQteItem _003C_003E4__this;

		public int continuousIndex;

		public int startIndex;

		public int areaSize;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteRingQteItem fishingQteRingQteItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016e;
					}
					val2 = fishingQteRingQteItem.GenerateAreaWithTexture(continuousIndex, EFishingAreaType.QteArea, startIndex, areaSize);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGenerateQteArea_003Ed__17>(ref val, ref this);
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
				if ((float)fishingQteRingQteItem.RandomRangeInt(0, 100) <= fishingQteRingQteItem.GameInfo.PerfectAppearRate)
				{
					int num2 = Math.Min(areaSize, fishingQteRingQteItem.RingConfig.PerfectSize);
					int num3 = startIndex;
					int num4 = (startIndex + num2) % 36;
					int num5 = startIndex;
					if (num4 >= num3)
					{
						num5 = fishingQteRingQteItem.RandomRangeInt(num3, num4 - num2 + 1);
					}
					else
					{
						int num6 = num3 + num2 - 1;
						num5 = fishingQteRingQteItem.RandomRangeInt(num3, num6 - num2 + 1) % 36;
					}
					val2 = fishingQteRingQteItem.GenerateAreaWithTexture(continuousIndex, EFishingAreaType.PerfectArea, num5, num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGenerateQteArea_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_016e;
				}
				goto end_IL_000e;
				IL_016e:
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

	protected FishingQteGameInfo GameInfo;

	protected FishingQteRingInfo RingInfo;

	protected IFishingQteConfig? RingConfig;

	private UUIItem? TextureRing;

	private Dictionary<int, FishingQteRingQteSingleItem> QteAreaTextures = new Dictionary<int, FishingQteRingQteSingleItem>();

	private Dictionary<int, FishingQteRingQteSingleItem> PerfectAreaTextures = new Dictionary<int, FishingQteRingQteSingleItem>();

	private List<FishingQteRingQteSingleItem> CachedTexture = new List<FishingQteRingQteSingleItem>();

	public FishingQteRingQteItem(FishingQteGameInfo GameInfo, FishingQteRingInfo RingInfo, IFishingQteConfig? RingConfig)
	{
		this.GameInfo = GameInfo;
		this.RingInfo = RingInfo;
		this.RingConfig = RingConfig;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TextureRing = GetItem(0);
		TextureRing.SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		TextureRing = null;
		QteAreaTextures.Clear();
		PerfectAreaTextures.Clear();
		CachedTexture.Clear();
	}

	private int GetAreaRandomSize(List<int> rangeConfig)
	{
		int result = 3;
		if (rangeConfig.Count == 2)
		{
			result = RandomRangeInt(rangeConfig[0], rangeConfig[1]);
		}
		return result;
	}

	private int RandomRangeInt(int start, int end)
	{
		return Math.Min(end, (int)Math.Floor(MathUtils.Instance.GetRandomRange((double)start, (double)(end + 1))));
	}

	public void ResetArea(int continuousIndex, EFishingAreaType areaType)
	{
		switch (areaType)
		{
		case EFishingAreaType.QteArea:
		{
			RingInfo.RemoveQteArea(continuousIndex);
			if (QteAreaTextures.TryGetValue(continuousIndex, out FishingQteRingQteSingleItem value2))
			{
				value2.SetUiActive(visibility: false);
				CachedTexture.Add(value2);
				QteAreaTextures.Remove(continuousIndex);
			}
			break;
		}
		case EFishingAreaType.PerfectArea:
		{
			RingInfo.RemovePerfectArea(continuousIndex);
			if (PerfectAreaTextures.TryGetValue(continuousIndex, out FishingQteRingQteSingleItem value))
			{
				value.SetUiActive(visibility: false);
				CachedTexture.Add(value);
				PerfectAreaTextures.Remove(continuousIndex);
			}
			break;
		}
		}
	}

	public void ResetAreaInLink(int continuousIndex, EFishingAreaType areaType)
	{
		switch (areaType)
		{
		case EFishingAreaType.QteArea:
			ResetArea(continuousIndex, EFishingAreaType.QteArea);
			if (PerfectAreaTextures.ContainsKey(continuousIndex))
			{
				ResetArea(continuousIndex, EFishingAreaType.PerfectArea);
			}
			break;
		case EFishingAreaType.PerfectArea:
			ResetArea(continuousIndex, EFishingAreaType.PerfectArea);
			ResetArea(continuousIndex, EFishingAreaType.QteArea);
			break;
		}
	}

	public void ResetAllArea()
	{
		foreach (int key in QteAreaTextures.Keys)
		{
			ResetArea(key, EFishingAreaType.QteArea);
		}
		foreach (int key2 in PerfectAreaTextures.Keys)
		{
			ResetArea(key2, EFishingAreaType.PerfectArea);
		}
	}

	[AsyncStateMachine(typeof(_003CGenerateAreaWithTexture_003Ed__16))]
	private UniTask GenerateAreaWithTexture(int continuousIndex, EFishingAreaType areaType, int startIndex, int areaSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CGenerateAreaWithTexture_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.continuousIndex = continuousIndex;
		obj.areaType = areaType;
		obj.startIndex = startIndex;
		obj.areaSize = areaSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGenerateAreaWithTexture_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGenerateQteArea_003Ed__17))]
	private UniTask GenerateQteArea(int continuousIndex, int startIndex, int areaSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CGenerateQteArea_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.continuousIndex = continuousIndex;
		obj.startIndex = startIndex;
		obj.areaSize = areaSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGenerateQteArea_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SpawnAreaAtValidArea(int continuousIndex, RingArea validArea)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int startCellIndex = validArea.StartCellIndex;
		int endCellIndex = validArea.EndCellIndex;
		int num = FishingQteDefine.calculateCellSize(startCellIndex, endCellIndex);
		int areaRandomSize = GetAreaRandomSize(RingConfig.RandomArea);
		if (num <= areaRandomSize)
		{
			GenerateQteArea(continuousIndex, startCellIndex, num);
		}
		else if (endCellIndex >= startCellIndex)
		{
			int startIndex = RandomRangeInt(startCellIndex, endCellIndex - areaRandomSize + 1);
			GenerateQteArea(continuousIndex, startIndex, areaRandomSize);
		}
		else
		{
			int num2 = startCellIndex + num - 1;
			int startIndex2 = RandomRangeInt(startCellIndex, num2 - areaRandomSize + 1) % 36;
			GenerateQteArea(continuousIndex, startIndex2, areaRandomSize);
		}
	}

	private void SpawnWholeRingAllArea()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		int num = (RingInfo.GetQteAreas().TryGetValue(0, out ContinuousRingArea value) ? value.StartCellIndex : 0);
		ResetAllArea();
		if (RingConfig.MultiBoxGroup == 0 || 36 % RingConfig.MultiBoxGroup != 0)
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)38, "[FishingQte]格子扩展配置有误：不可被等分", new ReadOnlySpan<(string, object)>(("配置组数", (object)RingConfig.MultiBoxGroup)));
			return;
		}
		int num2 = 36 / RingConfig.MultiBoxGroup;
		int multiBoxGroup = RingConfig.MultiBoxGroup;
		int num3 = RandomRangeInt(1, 36);
		if (multiBoxGroup == 1 && num != 0)
		{
			int areaRandomSize = GetAreaRandomSize(RingConfig.RandomArea);
			int startIndex = (num + 18) % 36;
			GenerateQteArea(0, startIndex, areaRandomSize);
			return;
		}
		for (int i = 0; i < multiBoxGroup; i++)
		{
			int areaRandomSize2 = GetAreaRandomSize(RingConfig.RandomArea);
			int startIndex2 = i * num2 + num3 + 1;
			GenerateQteArea(i, startIndex2, areaRandomSize2);
		}
	}

	private void SpawnIncompleteRingAllArea()
	{
		ResetAllArea();
		List<RingArea> validAreas = RingInfo.GetValidAreas();
		for (int i = 0; i < validAreas.Count; i++)
		{
			SpawnAreaAtValidArea(i, validAreas[i]);
		}
	}

	public void InitAllQteAreas()
	{
		if (RingInfo.IsWholeRing)
		{
			SpawnWholeRingAllArea();
		}
		else
		{
			SpawnIncompleteRingAllArea();
		}
	}

	public void SpawnContinuousArea(int continuousIndex, EFishingAreaType type = EFishingAreaType.QteArea)
	{
		if (RingInfo.IsWholeRing)
		{
			switch (RingConfig.RefreshType)
			{
			case 1:
				SpawnWholeRingAllArea();
				break;
			case 2:
				ResetAreaInLink(continuousIndex, type);
				if (RingInfo.GetQteAreas().Count == 0)
				{
					SpawnWholeRingAllArea();
				}
				break;
			case 0:
				break;
			}
		}
		else
		{
			List<RingArea> validAreas = RingInfo.GetValidAreas();
			ResetAreaInLink(continuousIndex, type);
			SpawnAreaAtValidArea(continuousIndex, validAreas[continuousIndex]);
		}
	}

	public UUIItem GetQteAreaTexture(int continuousIndex)
	{
		return QteAreaTextures[continuousIndex].GetRootItem();
	}

	public UUIItem GetPerfectAreaTexture(int continuousIndex)
	{
		return PerfectAreaTextures[continuousIndex].GetRootItem();
	}

	public void PlayAnim(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Fail":
			foreach (FishingQteRingQteSingleItem value in QteAreaTextures.Values)
			{
				value.PlayAnim(sequenceName);
			}
			{
				foreach (FishingQteRingQteSingleItem value2 in PerfectAreaTextures.Values)
				{
					value2.PlayAnim(sequenceName);
				}
				break;
			}
		case "Success":
		{
			foreach (FishingQteRingQteSingleItem value3 in QteAreaTextures.Values)
			{
				value3.PlayAnim(sequenceName);
			}
			break;
		}
		case "PerfectQte":
		{
			foreach (FishingQteRingQteSingleItem value4 in PerfectAreaTextures.Values)
			{
				value4.PlayAnim(sequenceName);
			}
			break;
		}
		}
	}
}
