using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcFavorChangeSyncDataPb : IMessage<NpcFavorChangeSyncDataPb>, IMessage, IEquatable<NpcFavorChangeSyncDataPb>, IDeepCloneable<NpcFavorChangeSyncDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NpcIdFieldNumber = 1;

	private int npcId_;

	public const int FavorAbsoluteFieldNumber = 3;

	private int favorAbsolute_;

	public const int FavorLevelFieldNumber = 4;

	private int favorLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NpcId
	{
		get
		{
			return npcId_;
		}
		set
		{
			npcId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FavorAbsolute
	{
		get
		{
			return favorAbsolute_;
		}
		set
		{
			favorAbsolute_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FavorLevel
	{
		get
		{
			return favorLevel_;
		}
		set
		{
			favorLevel_ = value;
		}
	}

	public static NpcFavorChangeSyncDataPb Create()
	{
		return new NpcFavorChangeSyncDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcFavorChangeSyncDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcFavorChangeSyncDataPb(NpcFavorChangeSyncDataPb other)
		: this()
	{
		npcId_ = other.npcId_;
		favorAbsolute_ = other.favorAbsolute_;
		favorLevel_ = other.favorLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcFavorChangeSyncDataPb Clone()
	{
		return new NpcFavorChangeSyncDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcFavorChangeSyncDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcFavorChangeSyncDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NpcId != other.NpcId)
		{
			return false;
		}
		if (FavorAbsolute != other.FavorAbsolute)
		{
			return false;
		}
		if (FavorLevel != other.FavorLevel)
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
		if (NpcId != 0)
		{
			num ^= NpcId.GetHashCode();
		}
		if (FavorAbsolute != 0)
		{
			num ^= FavorAbsolute.GetHashCode();
		}
		if (FavorLevel != 0)
		{
			num ^= FavorLevel.GetHashCode();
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
		if (NpcId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(NpcId);
		}
		if (FavorAbsolute != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FavorAbsolute);
		}
		if (FavorLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FavorLevel);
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
		if (NpcId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcId);
		}
		if (FavorAbsolute != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FavorAbsolute);
		}
		if (FavorLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FavorLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcFavorChangeSyncDataPb other)
	{
		if (other != null)
		{
			if (other.NpcId != 0)
			{
				NpcId = other.NpcId;
			}
			if (other.FavorAbsolute != 0)
			{
				FavorAbsolute = other.FavorAbsolute;
			}
			if (other.FavorLevel != 0)
			{
				FavorLevel = other.FavorLevel;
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
				NpcId = input.ReadInt32();
				break;
			case 24u:
				FavorAbsolute = input.ReadInt32();
				break;
			case 32u:
				FavorLevel = input.ReadInt32();
				break;
			}
		}
	}
}
