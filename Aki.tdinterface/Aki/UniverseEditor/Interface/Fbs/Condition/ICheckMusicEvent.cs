using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckMusicEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMusicCondition MusicEventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMusicCondition.NONE;
			}
			return (TMusicCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckMusicEvent GetRootAsICheckMusicEvent(ByteBuffer _bb)
	{
		return GetRootAsICheckMusicEvent(_bb, default);
	}

	public static ICheckMusicEvent GetRootAsICheckMusicEvent(ByteBuffer _bb, ICheckMusicEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckMusicEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MusicEvent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckFlForestMusicBeats MusicEventAsICheckFlForestMusicBeats()
	{
		return this.MusicEvent<ICheckFlForestMusicBeats>().Value;
	}

	public ICheckHcMusicBeats MusicEventAsICheckHcMusicBeats()
	{
		return this.MusicEvent<ICheckHcMusicBeats>().Value;
	}
}
