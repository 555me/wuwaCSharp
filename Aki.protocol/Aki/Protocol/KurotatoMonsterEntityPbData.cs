using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoMonsterEntityPbData : IMessage<KurotatoMonsterEntityPbData>, IMessage, IEquatable<KurotatoMonsterEntityPbData>, IDeepCloneable<KurotatoMonsterEntityPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SpawnConfigIdFieldNumber = 1;

	private static readonly int SpawnConfigIdDefaultValue;

	private int spawnConfigId_;

	public const int SpawnConfigGroupIndexFieldNumber = 2;

	private static readonly int SpawnConfigGroupIndexDefaultValue;

	private int spawnConfigGroupIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpawnConfigId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return spawnConfigId_;
			}
			return SpawnConfigIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			spawnConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSpawnConfigId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpawnConfigGroupIndex
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return spawnConfigGroupIndex_;
			}
			return SpawnConfigGroupIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			spawnConfigGroupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSpawnConfigGroupIndex => (_hasBits0 & 2) != 0;

	public static KurotatoMonsterEntityPbData Create()
	{
		return new KurotatoMonsterEntityPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoMonsterEntityPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoMonsterEntityPbData(KurotatoMonsterEntityPbData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		spawnConfigId_ = other.spawnConfigId_;
		spawnConfigGroupIndex_ = other.spawnConfigGroupIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoMonsterEntityPbData Clone()
	{
		return new KurotatoMonsterEntityPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSpawnConfigId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSpawnConfigGroupIndex()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoMonsterEntityPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoMonsterEntityPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SpawnConfigId != other.SpawnConfigId)
		{
			return false;
		}
		if (SpawnConfigGroupIndex != other.SpawnConfigGroupIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HasSpawnConfigId)
		{
			num ^= SpawnConfigId.GetHashCode();
		}
		if (HasSpawnConfigGroupIndex)
		{
			num ^= SpawnConfigGroupIndex.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasSpawnConfigId)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SpawnConfigId);
		}
		if (HasSpawnConfigGroupIndex)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SpawnConfigGroupIndex);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HasSpawnConfigId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpawnConfigId);
		}
		if (HasSpawnConfigGroupIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpawnConfigGroupIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoMonsterEntityPbData other)
	{
		if (other != null)
		{
			if (other.HasSpawnConfigId)
			{
				SpawnConfigId = other.SpawnConfigId;
			}
			if (other.HasSpawnConfigGroupIndex)
			{
				SpawnConfigGroupIndex = other.SpawnConfigGroupIndex;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				SpawnConfigId = input.ReadInt32();
				break;
			case 16u:
				SpawnConfigGroupIndex = input.ReadInt32();
				break;
			}
		}
	}
}
