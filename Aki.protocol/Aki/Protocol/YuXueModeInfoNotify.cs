using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.YuXueModeInfoNotify)]
public sealed class YuXueModeInfoNotify : IMessage<YuXueModeInfoNotify>, IMessage, IEquatable<YuXueModeInfoNotify>, IDeepCloneable<YuXueModeInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GlobalSettingFieldNumber = 5;

	private int globalSetting_;

	public const int BtObjYuXueModeInfosFieldNumber = 15;

	private static readonly FieldCodec<BtObjYuXueModeInfo> _repeated_btObjYuXueModeInfos_codec = FieldCodec.ForMessage<BtObjYuXueModeInfo>(122u, BtObjYuXueModeInfo.Parser);

	private readonly RepeatedField<BtObjYuXueModeInfo> btObjYuXueModeInfos_ = new RepeatedField<BtObjYuXueModeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GlobalSetting
	{
		get
		{
			return globalSetting_;
		}
		set
		{
			globalSetting_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BtObjYuXueModeInfo> BtObjYuXueModeInfos => btObjYuXueModeInfos_;

	public static YuXueModeInfoNotify Create()
	{
		return new YuXueModeInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public YuXueModeInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public YuXueModeInfoNotify(YuXueModeInfoNotify other)
		: this()
	{
		globalSetting_ = other.globalSetting_;
		btObjYuXueModeInfos_ = other.btObjYuXueModeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public YuXueModeInfoNotify Clone()
	{
		return new YuXueModeInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as YuXueModeInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(YuXueModeInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GlobalSetting != other.GlobalSetting)
		{
			return false;
		}
		if (!btObjYuXueModeInfos_.Equals(other.btObjYuXueModeInfos_))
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
		if (GlobalSetting != 0)
		{
			num ^= GlobalSetting.GetHashCode();
		}
		num ^= ((object)btObjYuXueModeInfos_).GetHashCode();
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
		if (GlobalSetting != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(GlobalSetting);
		}
		btObjYuXueModeInfos_.WriteTo(ref output, _repeated_btObjYuXueModeInfos_codec);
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
		if (GlobalSetting != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GlobalSetting);
		}
		num += btObjYuXueModeInfos_.CalculateSize(_repeated_btObjYuXueModeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(YuXueModeInfoNotify other)
	{
		if (other != null)
		{
			if (other.GlobalSetting != 0)
			{
				GlobalSetting = other.GlobalSetting;
			}
			btObjYuXueModeInfos_.Add((IEnumerable<BtObjYuXueModeInfo>)other.btObjYuXueModeInfos_);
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
			case 40u:
				GlobalSetting = input.ReadInt32();
				break;
			case 122u:
				btObjYuXueModeInfos_.AddEntriesFrom(ref input, _repeated_btObjYuXueModeInfos_codec);
				break;
			}
		}
	}
}
