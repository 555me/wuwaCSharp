using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CommonUiSettingNotify)]
public sealed class CommonUiSettingNotify : IMessage<CommonUiSettingNotify>, IMessage, IEquatable<CommonUiSettingNotify>, IDeepCloneable<CommonUiSettingNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CommonUiButtonSettingFieldNumber = 12;

	private static readonly FieldCodec<MobileButtonSetting> _repeated_commonUiButtonSetting_codec = FieldCodec.ForMessage<MobileButtonSetting>(98u, MobileButtonSetting.Parser);

	private readonly RepeatedField<MobileButtonSetting> commonUiButtonSetting_ = new RepeatedField<MobileButtonSetting>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MobileButtonSetting> CommonUiButtonSetting => commonUiButtonSetting_;

	public static CommonUiSettingNotify Create()
	{
		return new CommonUiSettingNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommonUiSettingNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommonUiSettingNotify(CommonUiSettingNotify other)
		: this()
	{
		commonUiButtonSetting_ = other.commonUiButtonSetting_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommonUiSettingNotify Clone()
	{
		return new CommonUiSettingNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CommonUiSettingNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CommonUiSettingNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!commonUiButtonSetting_.Equals(other.commonUiButtonSetting_))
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
		num ^= ((object)commonUiButtonSetting_).GetHashCode();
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
		commonUiButtonSetting_.WriteTo(ref output, _repeated_commonUiButtonSetting_codec);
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
		num += commonUiButtonSetting_.CalculateSize(_repeated_commonUiButtonSetting_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CommonUiSettingNotify other)
	{
		if (other != null)
		{
			commonUiButtonSetting_.Add((IEnumerable<MobileButtonSetting>)other.commonUiButtonSetting_);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				commonUiButtonSetting_.AddEntriesFrom(ref input, _repeated_commonUiButtonSetting_codec);
			}
		}
	}
}
