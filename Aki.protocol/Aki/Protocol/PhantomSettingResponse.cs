using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomSettingResponse)]
public sealed class PhantomSettingResponse : IMessage<PhantomSettingResponse>, IMessage, IEquatable<PhantomSettingResponse>, IDeepCloneable<PhantomSettingResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AutoLockSettingsFieldNumber = 13;

	private static readonly FieldCodec<OnePhantomSetting> _repeated_autoLockSettings_codec = FieldCodec.ForMessage<OnePhantomSetting>(106u, OnePhantomSetting.Parser);

	private readonly RepeatedField<OnePhantomSetting> autoLockSettings_ = new RepeatedField<OnePhantomSetting>();

	public const int AutoDisuseSettingsFieldNumber = 1;

	private static readonly FieldCodec<OnePhantomSetting> _repeated_autoDisuseSettings_codec = FieldCodec.ForMessage<OnePhantomSetting>(10u, OnePhantomSetting.Parser);

	private readonly RepeatedField<OnePhantomSetting> autoDisuseSettings_ = new RepeatedField<OnePhantomSetting>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnePhantomSetting> AutoLockSettings => autoLockSettings_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnePhantomSetting> AutoDisuseSettings => autoDisuseSettings_;

	public static PhantomSettingResponse Create()
	{
		return new PhantomSettingResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingResponse(PhantomSettingResponse other)
		: this()
	{
		autoLockSettings_ = other.autoLockSettings_.Clone();
		autoDisuseSettings_ = other.autoDisuseSettings_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingResponse Clone()
	{
		return new PhantomSettingResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomSettingResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomSettingResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!autoLockSettings_.Equals(other.autoLockSettings_))
		{
			return false;
		}
		if (!autoDisuseSettings_.Equals(other.autoDisuseSettings_))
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
		num ^= ((object)autoLockSettings_).GetHashCode();
		num ^= ((object)autoDisuseSettings_).GetHashCode();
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
		autoDisuseSettings_.WriteTo(ref output, _repeated_autoDisuseSettings_codec);
		autoLockSettings_.WriteTo(ref output, _repeated_autoLockSettings_codec);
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
		num += autoLockSettings_.CalculateSize(_repeated_autoLockSettings_codec);
		num += autoDisuseSettings_.CalculateSize(_repeated_autoDisuseSettings_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomSettingResponse other)
	{
		if (other != null)
		{
			autoLockSettings_.Add((IEnumerable<OnePhantomSetting>)other.autoLockSettings_);
			autoDisuseSettings_.Add((IEnumerable<OnePhantomSetting>)other.autoDisuseSettings_);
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
			case 10u:
				autoDisuseSettings_.AddEntriesFrom(ref input, _repeated_autoDisuseSettings_codec);
				break;
			case 106u:
				autoLockSettings_.AddEntriesFrom(ref input, _repeated_autoLockSettings_codec);
				break;
			}
		}
	}
}
