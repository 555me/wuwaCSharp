using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EntitySkillPreload : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ActorBlueprint
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LoadType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsCommon
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HasMontagePath
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ActorClassLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AnimationsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EffectsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AudiosLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MeshesLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MaterialsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AnimationBlueprintsLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OthersLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static EntitySkillPreload GetRootAsEntitySkillPreload(ByteBuffer _bb)
	{
		return GetRootAsEntitySkillPreload(_bb, default);
	}

	public static EntitySkillPreload GetRootAsEntitySkillPreload(ByteBuffer _bb, EntitySkillPreload obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EntitySkillPreload __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActorBlueprintBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetActorBlueprintArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string ActorClass(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Animations(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Effects(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Audios(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Meshes(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Materials(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string AnimationBlueprints(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Others(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] ActorClass()
	{
		return ActorClassIter().ToArray();
	}

	public IEnumerable<string> ActorClassIter()
	{
		int length = ActorClassLength;
		for (int i = 0; i < length; i++)
		{
			string text = ActorClass(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] AnimationBlueprints()
	{
		return AnimationBlueprintsIter().ToArray();
	}

	public IEnumerable<string> AnimationBlueprintsIter()
	{
		int length = AnimationBlueprintsLength;
		for (int i = 0; i < length; i++)
		{
			string text = AnimationBlueprints(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] Animations()
	{
		return AnimationsIter().ToArray();
	}

	public IEnumerable<string> AnimationsIter()
	{
		int length = AnimationsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Animations(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] Audios()
	{
		return AudiosIter().ToArray();
	}

	public IEnumerable<string> AudiosIter()
	{
		int length = AudiosLength;
		for (int i = 0; i < length; i++)
		{
			string text = Audios(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] Effects()
	{
		return EffectsIter().ToArray();
	}

	public IEnumerable<string> EffectsIter()
	{
		int length = EffectsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Effects(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] Materials()
	{
		return MaterialsIter().ToArray();
	}

	public IEnumerable<string> MaterialsIter()
	{
		int length = MaterialsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Materials(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] Meshes()
	{
		return MeshesIter().ToArray();
	}

	public IEnumerable<string> MeshesIter()
	{
		int length = MeshesLength;
		for (int i = 0; i < length; i++)
		{
			string text = Meshes(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] Others()
	{
		return OthersIter().ToArray();
	}

	public IEnumerable<string> OthersIter()
	{
		int length = OthersLength;
		for (int i = 0; i < length; i++)
		{
			string text = Others(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
