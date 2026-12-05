using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInterludeActions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InterludeActionListLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DestroyEntityIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsFadeIn
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsFadeOut
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInterludeActions GetRootAsIInterludeActions(ByteBuffer _bb)
	{
		return GetRootAsIInterludeActions(_bb, default);
	}

	public static IInterludeActions GetRootAsIInterludeActions(ByteBuffer _bb, IInterludeActions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInterludeActions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? InterludeActionList(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int DestroyEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDestroyEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetDestroyEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IInterludeActions> CreateIInterludeActions(FlatBufferBuilder builder, VectorOffset InterludeActionListOffset = default(VectorOffset), VectorOffset DestroyEntityIdsOffset = default(VectorOffset), bool IsFadeIn = false, bool IsFadeOut = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDestroyEntityIds(builder, DestroyEntityIdsOffset);
		AddInterludeActionList(builder, InterludeActionListOffset);
		AddNullMask(builder, NullMask);
		AddIsFadeOut(builder, IsFadeOut);
		AddIsFadeIn(builder, IsFadeIn);
		return EndIInterludeActions(builder);
	}

	public static void StartIInterludeActions(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddInterludeActionList(FlatBufferBuilder builder, VectorOffset interludeActionListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, interludeActionListOffset.Value, 0);
	}

	public static VectorOffset CreateInterludeActionListVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInterludeActionListVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInterludeActionListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInterludeActionListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInterludeActionListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDestroyEntityIds(FlatBufferBuilder builder, VectorOffset destroyEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, destroyEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateDestroyEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDestroyEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDestroyEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDestroyEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDestroyEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsFadeIn(FlatBufferBuilder builder, bool isFadeIn)
	{
		builder.AddBool(2, isFadeIn, false);
	}

	public static void AddIsFadeOut(FlatBufferBuilder builder, bool isFadeOut)
	{
		builder.AddBool(3, isFadeOut, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IInterludeActions> EndIInterludeActions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInterludeActions>(builder.EndTable());
	}

	public IInterludeActionsT UnPack()
	{
		IInterludeActionsT interludeActionsT = new IInterludeActionsT();
		UnPackTo(interludeActionsT);
		return interludeActionsT;
	}

	public void UnPackTo(IInterludeActionsT _o)
	{
		_o.InterludeActionList = new List<IActionInfoT>();
		for (int i = 0; i < InterludeActionListLength; i++)
		{
			_o.InterludeActionList.Add(InterludeActionList(i).HasValue ? InterludeActionList(i).Value.UnPack() : null);
		}
		_o.DestroyEntityIds = new List<int>();
		for (int j = 0; j < DestroyEntityIdsLength; j++)
		{
			_o.DestroyEntityIds.Add(DestroyEntityIds(j));
		}
		_o.IsFadeIn = IsFadeIn;
		_o.IsFadeOut = IsFadeOut;
		_o.NullMask = NullMask;
	}

	public static Offset<IInterludeActions> Pack(FlatBufferBuilder builder, IInterludeActionsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset interludeActionListOffset = default;
		if (_o.InterludeActionList != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.InterludeActionList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.InterludeActionList[i]);
			}
			interludeActionListOffset = CreateInterludeActionListVector(builder, array);
		}
		VectorOffset destroyEntityIdsOffset = default;
		if (_o.DestroyEntityIds != null)
		{
			int[] data = _o.DestroyEntityIds.ToArray();
			destroyEntityIdsOffset = CreateDestroyEntityIdsVector(builder, data);
		}
		return CreateIInterludeActions(builder, interludeActionListOffset, destroyEntityIdsOffset, _o.IsFadeIn, _o.IsFadeOut, _o.NullMask);
	}
}
