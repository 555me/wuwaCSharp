using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MapMarkShowIdInfoUpdateNotify)]
public sealed class MapMarkShowIdInfoUpdateNotify : IMessage<MapMarkShowIdInfoUpdateNotify>, IMessage, IEquatable<MapMarkShowIdInfoUpdateNotify>, IDeepCloneable<MapMarkShowIdInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MarkIdFieldNumber = 5;

	private int markId_;

	public const int IsShowFieldNumber = 13;

	private bool isShow_;

	public const int NeedFocusFieldNumber = 4;

	private bool needFocus_;

	public const int ShowFlagFieldNumber = 8;

	private uint showFlag_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShow
	{
		get
		{
			return isShow_;
		}
		set
		{
			isShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedFocus
	{
		get
		{
			return needFocus_;
		}
		set
		{
			needFocus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ShowFlag
	{
		get
		{
			return showFlag_;
		}
		set
		{
			showFlag_ = value;
		}
	}

	public static MapMarkShowIdInfoUpdateNotify Create()
	{
		return new MapMarkShowIdInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkShowIdInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkShowIdInfoUpdateNotify(MapMarkShowIdInfoUpdateNotify other)
		: this()
	{
		markId_ = other.markId_;
		isShow_ = other.isShow_;
		needFocus_ = other.needFocus_;
		showFlag_ = other.showFlag_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkShowIdInfoUpdateNotify Clone()
	{
		return new MapMarkShowIdInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MapMarkShowIdInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MapMarkShowIdInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MarkId != other.MarkId)
		{
			return false;
		}
		if (IsShow != other.IsShow)
		{
			return false;
		}
		if (NeedFocus != other.NeedFocus)
		{
			return false;
		}
		if (ShowFlag != other.ShowFlag)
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
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
		}
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
		}
		if (NeedFocus)
		{
			num ^= NeedFocus.GetHashCode();
		}
		if (ShowFlag != 0)
		{
			num ^= ShowFlag.GetHashCode();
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
		if (NeedFocus)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(NeedFocus);
		}
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MarkId);
		}
		if (ShowFlag != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteUInt32(ShowFlag);
		}
		if (IsShow)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsShow);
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
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (IsShow)
		{
			num += 2;
		}
		if (NeedFocus)
		{
			num += 2;
		}
		if (ShowFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ShowFlag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MapMarkShowIdInfoUpdateNotify other)
	{
		if (other != null)
		{
			if (other.MarkId != 0)
			{
				MarkId = other.MarkId;
			}
			if (other.IsShow)
			{
				IsShow = other.IsShow;
			}
			if (other.NeedFocus)
			{
				NeedFocus = other.NeedFocus;
			}
			if (other.ShowFlag != 0)
			{
				ShowFlag = other.ShowFlag;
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
			case 32u:
				NeedFocus = input.ReadBool();
				break;
			case 40u:
				MarkId = input.ReadInt32();
				break;
			case 64u:
				ShowFlag = input.ReadUInt32();
				break;
			case 104u:
				IsShow = input.ReadBool();
				break;
			}
		}
	}
}
