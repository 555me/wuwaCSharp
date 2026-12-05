using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

[Controller(0)]
public class CreatureGroupController : ControllerBase
{
	private readonly DisjointSet<long> BindEntityGroups = new DisjointSet<long>();

	private readonly BindGroupEntityWhiteFilter BindGroupEntityWhiteFilter = new BindGroupEntityWhiteFilter();

	private bool RefreshBindGroupLock;

	private readonly Dictionary<long, string> RefreshBindGroupCache = new Dictionary<long, string>();

	private static CreatureGroupController? _Instance;

	public static CreatureGroupController Instance => _Instance;

	protected override bool OnClear()
	{
		BindEntityGroups.Clear();
		BindGroupEntityWhiteFilter.Cleanup();
		return ((ControllerBase)this).OnClear();
	}

	public void AddBindEntity(long creatureDataIdA, long creatureDataIdB)
	{
		BindEntityGroups.Union(creatureDataIdA, creatureDataIdB);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataIdA", creatureDataIdA);
		buffer[1] = ("CreatureDataIdB", creatureDataIdB);
		instance.Info((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组] 建立实体绑定", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool HasBindGroup(long creatureDataId)
	{
		return BindEntityGroups.Has(creatureDataId);
	}

	public IReadOnlyList<long>? GetBindGroup(long creatureDataId)
	{
		return BindEntityGroups.GetSet(creatureDataId);
	}

	private Nullable GetHighestExecutedFlag(long creatureDataId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity == null || !entity.Valid || entity.Entity == null)
		{
			return null;
		}
		EExecutedFlag flag = ((Entity)entity.Entity).Flag;
		if ((flag & 0x80) != 0)
		{
			return (EExecutedFlag)128;
		}
		if ((flag & 0x40) != 0)
		{
			return (EExecutedFlag)64;
		}
		if ((flag & 0x20) != 0)
		{
			return (EExecutedFlag)32;
		}
		if ((flag & 0x10) != 0)
		{
			return (EExecutedFlag)16;
		}
		if ((flag & 8) != 0)
		{
			return (EExecutedFlag)8;
		}
		if ((flag & 4) != 0)
		{
			return (EExecutedFlag)4;
		}
		if ((flag & 1) != 0)
		{
			return (EExecutedFlag)1;
		}
		return (EExecutedFlag)0;
	}

	private EExecutedFlag GetHighestExecutedFlagInBindGroup(IReadOnlyList<long> bindGroup)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		//IL_0030: Expected I4, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		EExecutedFlag val = (EExecutedFlag)8;
		foreach (long item in bindGroup)
		{
			Nullable highestExecutedFlag = GetHighestExecutedFlag(item);
			if (highestExecutedFlag.HasValue)
			{
				val = (EExecutedFlag)Math.Max((int)val, (int)highestExecutedFlag.Value);
			}
		}
		return val;
	}

	private EExecutedFlag GetLowestExecutedFlagInBindGroup(IReadOnlyList<long> bindGroup)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		//IL_0031: Expected I4, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		EExecutedFlag val = (EExecutedFlag)32;
		foreach (long item in bindGroup)
		{
			Nullable highestExecutedFlag = GetHighestExecutedFlag(item);
			if (highestExecutedFlag.HasValue)
			{
				val = (EExecutedFlag)Math.Min((int)val, (int)highestExecutedFlag.Value);
			}
		}
		return val;
	}

	private void ReleaseRefreshBindGroupLock()
	{
		RefreshBindGroupLock = false;
		if (RefreshBindGroupCache.Count <= 0)
		{
			return;
		}
		long num = 0L;
		using (Dictionary<long, string>.KeyCollection.Enumerator enumerator = RefreshBindGroupCache.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current;
			}
		}
		string reason = RefreshBindGroupCache[num];
		RefreshBindGroupCache.Remove(num);
		RefreshBindGroup(num, reason);
	}

	public void RefreshBindGroup(long creatureDataId, string reason)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Invalid comparison between Unknown and I4
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Invalid comparison between Unknown and I4
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<long> bindGroup = GetBindGroup(creatureDataId);
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", creatureDataId);
		buffer[1] = ("bindGroup", bindGroup);
		buffer[2] = ("EntityId", entity?.Id);
		buffer[3] = ("reason", reason);
		ReadOnlySpan<(string, object)> readOnlySpan = buffer;
		if (bindGroup == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组] 实体不在实体组中", readOnlySpan);
			ReleaseRefreshBindGroupLock();
			return;
		}
		EExecutedFlag highestExecutedFlagInBindGroup = GetHighestExecutedFlagInBindGroup(bindGroup);
		EExecutedFlag lowestExecutedFlagInBindGroup = GetLowestExecutedFlagInBindGroup(bindGroup);
		ReadOnlySpan<(string, object)> readOnlySpan2 = readOnlySpan;
		int num = 0;
		(string, object)[] array = new (string, object)[2 + readOnlySpan2.Length];
		readOnlySpan2.CopyTo(new Span<(string, object)>(array).Slice(num, readOnlySpan2.Length));
		num += readOnlySpan2.Length;
		array[num] = ("highestFlag", highestExecutedFlagInBindGroup);
		num++;
		array[num] = ("lowestFlag", lowestExecutedFlagInBindGroup);
		readOnlySpan = new ReadOnlySpan<(string, object)>(array);
		if ((int)lowestExecutedFlagInBindGroup >= 32)
		{
			Log.Instance.Info((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组] 实体组激活完毕，删除实体组及相应缓存", readOnlySpan);
			foreach (long item in bindGroup)
			{
				RefreshBindGroupCache.Remove(item);
			}
			BindEntityGroups.DeleteSet(creatureDataId);
			EventSystem.Instance.Emit(EEventName.RemoveEntityFromBindGroup, bindGroup);
			ReleaseRefreshBindGroupLock();
			return;
		}
		if (RefreshBindGroupLock)
		{
			RefreshBindGroupCache[creatureDataId] = reason;
			return;
		}
		RefreshBindGroupLock = true;
		if (lowestExecutedFlagInBindGroup >= highestExecutedFlagInBindGroup)
		{
			Log.Instance.Info((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组] 整组推进生命周期", readOnlySpan);
			foreach (long item2 in bindGroup)
			{
				ForwardEntityLifeCycle(item2);
			}
		}
		else if ((int)highestExecutedFlagInBindGroup > 8)
		{
			Log.Instance.Info((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组] 部分推进生命周期", readOnlySpan);
			foreach (long item3 in bindGroup)
			{
				Nullable highestExecutedFlag = GetHighestExecutedFlag(item3);
				if (highestExecutedFlag.HasValue && highestExecutedFlag.Value < highestExecutedFlagInBindGroup)
				{
					ForwardEntityLifeCycle(item3);
				}
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组] 同组尚未start，暂时阻塞", readOnlySpan);
		}
		ReleaseRefreshBindGroupLock();
	}

	private void ForwardEntityLifeCycle(long creatureDataId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		Nullable highestExecutedFlag = GetHighestExecutedFlag(creatureDataId);
		if (entity == null || !entity.Valid || entity.Entity == null)
		{
			return;
		}
		if (!highestExecutedFlag.HasValue || (int)highestExecutedFlag.Value == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", creatureDataId);
			buffer[1] = ("EntityId", entity.Id);
			buffer[2] = ("ExecutedFlag", highestExecutedFlag);
			instance.Error((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组]实体Flag为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if ((int)highestExecutedFlag.Value >= 8 && (int)highestExecutedFlag.Value < 32)
		{
			if ((int)highestExecutedFlag.Value == 8)
			{
				CreatureController.Instance.ActivateEntityRequest(entity);
				return;
			}
			if ((int)highestExecutedFlag.Value == 16)
			{
				EntitySystem.Instance.PostActive((Entity)(object)entity.Entity);
				RefreshBindGroup(creatureDataId, "postActive");
				return;
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", creatureDataId);
			buffer2[1] = ("EntityId", entity.Id);
			buffer2[2] = ("ExecutedFlag", highestExecutedFlag);
			instance2.Error((ELogModule)9, (ELogAuthor)20, "[实体生命周期:实体绑组]预期外的flag类型", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void RemoveFromBindGroup(long creatureDataId, string reason)
	{
		IReadOnlyList<long> bindGroup = GetBindGroup(creatureDataId);
		if (bindGroup == null)
		{
			return;
		}
		long? num = null;
		foreach (long item in bindGroup)
		{
			if (item != creatureDataId)
			{
				num = item;
				break;
			}
		}
		BindEntityGroups.Delete(creatureDataId);
		EventSystem.Instance.Emit(EEventName.RemoveEntityFromBindGroup, (IReadOnlyList<long>)new _003C_003Ez__ReadOnlySingleElementList<long>(creatureDataId));
		if (num.HasValue)
		{
			if (HasBindGroup(num.Value))
			{
				RefreshBindGroup(num.Value, reason);
			}
			else
			{
				ForwardEntityLifeCycle(num.Value);
			}
		}
	}

	public static CreatureGroupController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CreatureGroupController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CreatureGroupController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
