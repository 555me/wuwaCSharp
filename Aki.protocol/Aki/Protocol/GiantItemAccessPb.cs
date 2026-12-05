using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GiantItemAccessPb : IMessage<GiantItemAccessPb>, IMessage, IEquatable<GiantItemAccessPb>, IDeepCloneable<GiantItemAccessPb>, IBufferMessage
{
	private static readonly MessageParser<GiantItemAccessPb> _parser = new MessageParser<GiantItemAccessPb>((Func<GiantItemAccessPb>)(() => new GiantItemAccessPb()));

	private UnknownFieldSet _unknownFields;

	public const int AccessIdFieldNumber = 1;

	private int accessId_;

	public const int ItemInfosFieldNumber = 2;

	private static readonly Codec<int, int> _map_itemInfos_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> itemInfos_ = new MapField<int, int>();

	public const int AccessStatusFieldNumber = 3;

	private GiantItemAccessStatus accessStatus_;

	public const int IsFinishFieldNumber = 4;

	private bool isFinish_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GiantItemAccessPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AccessId
	{
		get
		{
			return accessId_;
		}
		set
		{
			accessId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ItemInfos => itemInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessStatus AccessStatus
	{
		get
		{
			return accessStatus_;
		}
		set
		{
			accessStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinish
	{
		get
		{
			return isFinish_;
		}
		set
		{
			isFinish_ = value;
		}
	}

	public static GiantItemAccessPb Create()
	{
		return new GiantItemAccessPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessPb(GiantItemAccessPb other)
		: this()
	{
		accessId_ = other.accessId_;
		itemInfos_ = other.itemInfos_.Clone();
		accessStatus_ = other.accessStatus_;
		isFinish_ = other.isFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessPb Clone()
	{
		return new GiantItemAccessPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantItemAccessPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantItemAccessPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AccessId != other.AccessId)
		{
			return false;
		}
		if (!ItemInfos.Equals(other.ItemInfos))
		{
			return false;
		}
		if (AccessStatus != other.AccessStatus)
		{
			return false;
		}
		if (IsFinish != other.IsFinish)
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
		if (AccessId != 0)
		{
			num ^= AccessId.GetHashCode();
		}
		num ^= ((object)ItemInfos).GetHashCode();
		if (AccessStatus != GiantItemAccessStatus.AccessLock)
		{
			num ^= AccessStatus.GetHashCode();
		}
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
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
		if (AccessId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AccessId);
		}
		itemInfos_.WriteTo(ref output, _map_itemInfos_codec);
		if (AccessStatus != GiantItemAccessStatus.AccessLock)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)AccessStatus);
		}
		if (IsFinish)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsFinish);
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
		if (AccessId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccessId);
		}
		num += itemInfos_.CalculateSize(_map_itemInfos_codec);
		if (AccessStatus != GiantItemAccessStatus.AccessLock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AccessStatus);
		}
		if (IsFinish)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantItemAccessPb other)
	{
		if (other != null)
		{
			if (other.AccessId != 0)
			{
				AccessId = other.AccessId;
			}
			itemInfos_.MergeFrom((IDictionary<int, int>)other.itemInfos_);
			if (other.AccessStatus != GiantItemAccessStatus.AccessLock)
			{
				AccessStatus = other.AccessStatus;
			}
			if (other.IsFinish)
			{
				IsFinish = other.IsFinish;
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
				AccessId = input.ReadInt32();
				break;
			case 18u:
				itemInfos_.AddEntriesFrom(ref input, _map_itemInfos_codec);
				break;
			case 24u:
				AccessStatus = (GiantItemAccessStatus)input.ReadEnum();
				break;
			case 32u:
				IsFinish = input.ReadBool();
				break;
			}
		}
	}
}
