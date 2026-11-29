using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPb : IMessage<NpcPb>, IMessage, IEquatable<NpcPb>, IDeepCloneable<NpcPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SplineEntityIdFieldNumber = 1;

	private int splineEntityId_;

	public const int SpawnEntityIdFieldNumber = 2;

	private int spawnEntityId_;

	public const int NpcStandPosFieldNumber = 3;

	private NpcStandPosPb npcStandPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SplineEntityId
	{
		get
		{
			return splineEntityId_;
		}
		set
		{
			splineEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpawnEntityId
	{
		get
		{
			return spawnEntityId_;
		}
		set
		{
			spawnEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcStandPosPb NpcStandPos
	{
		get
		{
			return npcStandPos_;
		}
		set
		{
			npcStandPos_ = value;
		}
	}

	public static NpcPb Create()
	{
		return new NpcPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPb(NpcPb other)
		: this()
	{
		splineEntityId_ = other.splineEntityId_;
		spawnEntityId_ = other.spawnEntityId_;
		npcStandPos_ = ((other.npcStandPos_ != null) ? other.npcStandPos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPb Clone()
	{
		return new NpcPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SplineEntityId != other.SplineEntityId)
		{
			return false;
		}
		if (SpawnEntityId != other.SpawnEntityId)
		{
			return false;
		}
		if (!object.Equals(NpcStandPos, other.NpcStandPos))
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
		if (SplineEntityId != 0)
		{
			num ^= SplineEntityId.GetHashCode();
		}
		if (SpawnEntityId != 0)
		{
			num ^= SpawnEntityId.GetHashCode();
		}
		if (npcStandPos_ != null)
		{
			num ^= NpcStandPos.GetHashCode();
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
		if (SplineEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SplineEntityId);
		}
		if (SpawnEntityId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SpawnEntityId);
		}
		if (npcStandPos_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)NpcStandPos);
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
		if (SplineEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineEntityId);
		}
		if (SpawnEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpawnEntityId);
		}
		if (npcStandPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcStandPos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SplineEntityId != 0)
		{
			SplineEntityId = other.SplineEntityId;
		}
		if (other.SpawnEntityId != 0)
		{
			SpawnEntityId = other.SpawnEntityId;
		}
		if (other.npcStandPos_ != null)
		{
			if (npcStandPos_ == null)
			{
				NpcStandPos = new NpcStandPosPb();
			}
			NpcStandPos.MergeFrom(other.NpcStandPos);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				SplineEntityId = input.ReadInt32();
				break;
			case 16u:
				SpawnEntityId = input.ReadInt32();
				break;
			case 26u:
				if (npcStandPos_ == null)
				{
					NpcStandPos = new NpcStandPosPb();
				}
				input.ReadMessage((IMessage)(object)NpcStandPos);
				break;
			}
		}
	}
}
