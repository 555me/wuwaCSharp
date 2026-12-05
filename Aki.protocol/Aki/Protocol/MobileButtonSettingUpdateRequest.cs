using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MobileButtonSettingUpdateRequest)]
public sealed class MobileButtonSettingUpdateRequest : IMessage<MobileButtonSettingUpdateRequest>, IMessage, IEquatable<MobileButtonSettingUpdateRequest>, IDeepCloneable<MobileButtonSettingUpdateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MobileButtonSettingsFieldNumber = 10;

	private static readonly FieldCodec<MobileButtonSetting> _repeated_mobileButtonSettings_codec = FieldCodec.ForMessage<MobileButtonSetting>(82u, MobileButtonSetting.Parser);

	private readonly RepeatedField<MobileButtonSetting> mobileButtonSettings_ = new RepeatedField<MobileButtonSetting>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MobileButtonSetting> MobileButtonSettings => mobileButtonSettings_;

	public static MobileButtonSettingUpdateRequest Create()
	{
		return new MobileButtonSettingUpdateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MobileButtonSettingUpdateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MobileButtonSettingUpdateRequest(MobileButtonSettingUpdateRequest other)
		: this()
	{
		mobileButtonSettings_ = other.mobileButtonSettings_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MobileButtonSettingUpdateRequest Clone()
	{
		return new MobileButtonSettingUpdateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MobileButtonSettingUpdateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MobileButtonSettingUpdateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!mobileButtonSettings_.Equals(other.mobileButtonSettings_))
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
		num ^= ((object)mobileButtonSettings_).GetHashCode();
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
		mobileButtonSettings_.WriteTo(ref output, _repeated_mobileButtonSettings_codec);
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
		num += mobileButtonSettings_.CalculateSize(_repeated_mobileButtonSettings_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MobileButtonSettingUpdateRequest other)
	{
		if (other != null)
		{
			mobileButtonSettings_.Add((IEnumerable<MobileButtonSetting>)other.mobileButtonSettings_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				mobileButtonSettings_.AddEntriesFrom(ref input, _repeated_mobileButtonSettings_codec);
			}
		}
	}
}
