using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AddMarkInfoNotify)]
public sealed class AddMarkInfoNotify : IMessage<AddMarkInfoNotify>, IMessage, IEquatable<AddMarkInfoNotify>, IDeepCloneable<AddMarkInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InfoFieldNumber = 9;

	private MarkPointInfo info_;

	public const int TreasureBoxMarkInfoFieldNumber = 10;

	private MarkTreasureBoxInfo treasureBoxMarkInfo_;

	public const int AttachMarkFieldNumber = 15;

	private AttachMarkInfo attachMark_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkPointInfo Info
	{
		get
		{
			return info_;
		}
		set
		{
			info_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkTreasureBoxInfo TreasureBoxMarkInfo
	{
		get
		{
			return treasureBoxMarkInfo_;
		}
		set
		{
			treasureBoxMarkInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttachMarkInfo AttachMark
	{
		get
		{
			return attachMark_;
		}
		set
		{
			attachMark_ = value;
		}
	}

	public static AddMarkInfoNotify Create()
	{
		return new AddMarkInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddMarkInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddMarkInfoNotify(AddMarkInfoNotify other)
		: this()
	{
		info_ = ((other.info_ != null) ? other.info_.Clone() : null);
		treasureBoxMarkInfo_ = ((other.treasureBoxMarkInfo_ != null) ? other.treasureBoxMarkInfo_.Clone() : null);
		attachMark_ = ((other.attachMark_ != null) ? other.attachMark_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddMarkInfoNotify Clone()
	{
		return new AddMarkInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddMarkInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddMarkInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Info, other.Info))
		{
			return false;
		}
		if (!object.Equals(TreasureBoxMarkInfo, other.TreasureBoxMarkInfo))
		{
			return false;
		}
		if (!object.Equals(AttachMark, other.AttachMark))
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
		if (info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (treasureBoxMarkInfo_ != null)
		{
			num ^= TreasureBoxMarkInfo.GetHashCode();
		}
		if (attachMark_ != null)
		{
			num ^= AttachMark.GetHashCode();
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
		if (info_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)Info);
		}
		if (treasureBoxMarkInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)TreasureBoxMarkInfo);
		}
		if (attachMark_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)AttachMark);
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
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Info);
		}
		if (treasureBoxMarkInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TreasureBoxMarkInfo);
		}
		if (attachMark_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttachMark);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddMarkInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.info_ != null)
		{
			if (info_ == null)
			{
				Info = new MarkPointInfo();
			}
			Info.MergeFrom(other.Info);
		}
		if (other.treasureBoxMarkInfo_ != null)
		{
			if (treasureBoxMarkInfo_ == null)
			{
				TreasureBoxMarkInfo = new MarkTreasureBoxInfo();
			}
			TreasureBoxMarkInfo.MergeFrom(other.TreasureBoxMarkInfo);
		}
		if (other.attachMark_ != null)
		{
			if (attachMark_ == null)
			{
				AttachMark = new AttachMarkInfo();
			}
			AttachMark.MergeFrom(other.AttachMark);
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
			case 74u:
				if (info_ == null)
				{
					Info = new MarkPointInfo();
				}
				input.ReadMessage((IMessage)(object)Info);
				break;
			case 82u:
				if (treasureBoxMarkInfo_ == null)
				{
					TreasureBoxMarkInfo = new MarkTreasureBoxInfo();
				}
				input.ReadMessage((IMessage)(object)TreasureBoxMarkInfo);
				break;
			case 122u:
				if (attachMark_ == null)
				{
					AttachMark = new AttachMarkInfo();
				}
				input.ReadMessage((IMessage)(object)AttachMark);
				break;
			}
		}
	}
}
