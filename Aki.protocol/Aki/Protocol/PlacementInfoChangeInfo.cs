using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlacementInfoChangeInfo : IMessage<PlacementInfoChangeInfo>, IMessage, IEquatable<PlacementInfoChangeInfo>, IDeepCloneable<PlacementInfoChangeInfo>, IBufferMessage
{
	private static readonly MessageParser<PlacementInfoChangeInfo> _parser = new MessageParser<PlacementInfoChangeInfo>((Func<PlacementInfoChangeInfo>)(() => new PlacementInfoChangeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlacementItemPbFieldNumber = 1;

	private PlacementItemPb placementItemPb_;

	public const int PlacementEntityIdFieldNumber = 2;

	private long placementEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlacementInfoChangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementItemPb PlacementItemPb
	{
		get
		{
			return placementItemPb_;
		}
		set
		{
			placementItemPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PlacementEntityId
	{
		get
		{
			return placementEntityId_;
		}
		set
		{
			placementEntityId_ = value;
		}
	}

	public static PlacementInfoChangeInfo Create()
	{
		return new PlacementInfoChangeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementInfoChangeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementInfoChangeInfo(PlacementInfoChangeInfo other)
		: this()
	{
		placementItemPb_ = ((other.placementItemPb_ != null) ? other.placementItemPb_.Clone() : null);
		placementEntityId_ = other.placementEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementInfoChangeInfo Clone()
	{
		return new PlacementInfoChangeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlacementInfoChangeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlacementInfoChangeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PlacementItemPb, other.PlacementItemPb))
		{
			return false;
		}
		if (PlacementEntityId != other.PlacementEntityId)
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
		if (placementItemPb_ != null)
		{
			num ^= PlacementItemPb.GetHashCode();
		}
		if (PlacementEntityId != 0L)
		{
			num ^= PlacementEntityId.GetHashCode();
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
		if (placementItemPb_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PlacementItemPb);
		}
		if (PlacementEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(PlacementEntityId);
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
		if (placementItemPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlacementItemPb);
		}
		if (PlacementEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PlacementEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlacementInfoChangeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.placementItemPb_ != null)
		{
			if (placementItemPb_ == null)
			{
				PlacementItemPb = new PlacementItemPb();
			}
			PlacementItemPb.MergeFrom(other.PlacementItemPb);
		}
		if (other.PlacementEntityId != 0L)
		{
			PlacementEntityId = other.PlacementEntityId;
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
			case 10u:
				if (placementItemPb_ == null)
				{
					PlacementItemPb = new PlacementItemPb();
				}
				input.ReadMessage((IMessage)(object)PlacementItemPb);
				break;
			case 16u:
				PlacementEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
