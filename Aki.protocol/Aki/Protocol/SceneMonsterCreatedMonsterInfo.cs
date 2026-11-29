using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneMonsterCreatedMonsterInfo : IMessage<SceneMonsterCreatedMonsterInfo>, IMessage, IEquatable<SceneMonsterCreatedMonsterInfo>, IDeepCloneable<SceneMonsterCreatedMonsterInfo>, IBufferMessage
{
	private static readonly MessageParser<SceneMonsterCreatedMonsterInfo> _parser = new MessageParser<SceneMonsterCreatedMonsterInfo>((Func<SceneMonsterCreatedMonsterInfo>)(() => new SceneMonsterCreatedMonsterInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PrefabIdFieldNumber = 1;

	private int prefabId_;

	public const int EntityConfigIdFieldNumber = 2;

	private int entityConfigId_;

	public const int BaseLifeFieldNumber = 3;

	private long baseLife_;

	public const int StateFieldNumber = 4;

	private int state_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SceneMonsterCreatedMonsterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PrefabId
	{
		get
		{
			return prefabId_;
		}
		set
		{
			prefabId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BaseLife
	{
		get
		{
			return baseLife_;
		}
		set
		{
			baseLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	public static SceneMonsterCreatedMonsterInfo Create()
	{
		return new SceneMonsterCreatedMonsterInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneMonsterCreatedMonsterInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneMonsterCreatedMonsterInfo(SceneMonsterCreatedMonsterInfo other)
		: this()
	{
		prefabId_ = other.prefabId_;
		entityConfigId_ = other.entityConfigId_;
		baseLife_ = other.baseLife_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneMonsterCreatedMonsterInfo Clone()
	{
		return new SceneMonsterCreatedMonsterInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneMonsterCreatedMonsterInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneMonsterCreatedMonsterInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PrefabId != other.PrefabId)
		{
			return false;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (BaseLife != other.BaseLife)
		{
			return false;
		}
		if (State != other.State)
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
		if (PrefabId != 0)
		{
			num ^= PrefabId.GetHashCode();
		}
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (BaseLife != 0L)
		{
			num ^= BaseLife.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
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
		if (PrefabId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PrefabId);
		}
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EntityConfigId);
		}
		if (BaseLife != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BaseLife);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(State);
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
		if (PrefabId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrefabId);
		}
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (BaseLife != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BaseLife);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneMonsterCreatedMonsterInfo other)
	{
		if (other != null)
		{
			if (other.PrefabId != 0)
			{
				PrefabId = other.PrefabId;
			}
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.BaseLife != 0L)
			{
				BaseLife = other.BaseLife;
			}
			if (other.State != 0)
			{
				State = other.State;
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
				PrefabId = input.ReadInt32();
				break;
			case 16u:
				EntityConfigId = input.ReadInt32();
				break;
			case 24u:
				BaseLife = input.ReadInt64();
				break;
			case 32u:
				State = input.ReadInt32();
				break;
			}
		}
	}
}
