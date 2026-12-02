; ModuleID = 'marshal_methods.armeabi-v7a.ll'
source_filename = "marshal_methods.armeabi-v7a.ll"
target datalayout = "e-m:e-p:32:32-Fi8-i64:64-v128:64:128-a:0:32-n32-S64"
target triple = "armv7-unknown-linux-android21"

%struct.MarshalMethodName = type {
	i64, ; uint64_t id
	ptr ; char* name
}

%struct.MarshalMethodsManagedClass = type {
	i32, ; uint32_t token
	ptr ; MonoClass klass
}

@assembly_image_cache = dso_local local_unnamed_addr global [45 x ptr] zeroinitializer, align 4

; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = dso_local local_unnamed_addr constant [90 x i32] [
	i32 2616222, ; 0: System.Net.NetworkInformation.dll => 0x27eb9e => 21
	i32 10166715, ; 1: System.Net.NameResolution.dll => 0x9b21bb => 20
	i32 42639949, ; 2: System.Threading.Thread => 0x28aa24d => 38
	i32 117431740, ; 3: System.Runtime.InteropServices => 0x6ffddbc => 30
	i32 122350210, ; 4: System.Threading.Channels.dll => 0x74aea82 => 37
	i32 142721839, ; 5: System.Net.WebHeaderCollection => 0x881c32f => 27
	i32 367780167, ; 6: System.IO.Pipes => 0x15ebe147 => 16
	i32 375677976, ; 7: System.Net.ServicePoint.dll => 0x16646418 => 25
	i32 379916513, ; 8: System.Threading.Thread.dll => 0x16a510e1 => 38
	i32 385762202, ; 9: System.Memory.dll => 0x16fe439a => 18
	i32 395744057, ; 10: _Microsoft.Android.Resource.Designer => 0x17969339 => 0
	i32 442565967, ; 11: System.Collections => 0x1a61054f => 5
	i32 469710990, ; 12: System.dll => 0x1bff388e => 40
	i32 498788369, ; 13: System.ObjectModel => 0x1dbae811 => 28
	i32 662205335, ; 14: System.Text.Encodings.Web.dll => 0x27787397 => 34
	i32 672442732, ; 15: System.Collections.Concurrent => 0x2814a96c => 2
	i32 683518922, ; 16: System.Net.Security => 0x28bdabca => 24
	i32 759454413, ; 17: System.Net.Requests => 0x2d445acd => 23
	i32 762598435, ; 18: System.IO.Pipes.dll => 0x2d745423 => 16
	i32 775507847, ; 19: System.IO.Compression => 0x2e394f87 => 15
	i32 823281589, ; 20: System.Private.Uri.dll => 0x311247b5 => 29
	i32 830298997, ; 21: System.IO.Compression.Brotli => 0x317d5b75 => 14
	i32 904024072, ; 22: System.ComponentModel.Primitives.dll => 0x35e25008 => 6
	i32 992768348, ; 23: System.Collections.dll => 0x3b2c715c => 5
	i32 1019214401, ; 24: System.Drawing => 0x3cbffa41 => 12
	i32 1036536393, ; 25: System.Drawing.Primitives.dll => 0x3dc84a49 => 11
	i32 1082857460, ; 26: System.ComponentModel.TypeConverter => 0x408b17f4 => 7
	i32 1098259244, ; 27: System => 0x41761b2c => 40
	i32 1208641965, ; 28: System.Diagnostics.Process => 0x480a69ad => 10
	i32 1324164729, ; 29: System.Linq => 0x4eed2679 => 17
	i32 1452070440, ; 30: System.Formats.Asn1.dll => 0x568cd628 => 13
	i32 1458022317, ; 31: System.Net.Security.dll => 0x56e7a7ad => 24
	i32 1462112819, ; 32: System.IO.Compression.dll => 0x57261233 => 15
	i32 1480492111, ; 33: System.IO.Compression.Brotli.dll => 0x583e844f => 14
	i32 1543031311, ; 34: System.Text.RegularExpressions.dll => 0x5bf8ca0f => 36
	i32 1639515021, ; 35: System.Net.Http.dll => 0x61b9038d => 19
	i32 1639986890, ; 36: System.Text.RegularExpressions => 0x61c036ca => 36
	i32 1657153582, ; 37: System.Runtime => 0x62c6282e => 32
	i32 1677501392, ; 38: System.Net.Primitives.dll => 0x63fca3d0 => 22
	i32 1679769178, ; 39: System.Security.Cryptography => 0x641f3e5a => 33
	i32 1780572499, ; 40: Mono.Android.Runtime.dll => 0x6a216153 => 43
	i32 1910275211, ; 41: System.Collections.NonGeneric.dll => 0x71dc7c8b => 3
	i32 2079903147, ; 42: System.Runtime.dll => 0x7bf8cdab => 32
	i32 2127167465, ; 43: System.Console => 0x7ec9ffe9 => 8
	i32 2142473426, ; 44: System.Collections.Specialized => 0x7fb38cd2 => 4
	i32 2193016926, ; 45: System.ObjectModel.dll => 0x82b6c85e => 28
	i32 2201231467, ; 46: System.Net.Http => 0x8334206b => 19
	i32 2295906218, ; 47: System.Net.Sockets => 0x88d8bfaa => 26
	i32 2305521784, ; 48: System.Private.CoreLib.dll => 0x896b7878 => 41
	i32 2353062107, ; 49: System.Net.Primitives => 0x8c40e0db => 22
	i32 2364910467, ; 50: VilaYacanto.Android.dll => 0x8cf5ab83 => 1
	i32 2435356389, ; 51: System.Console.dll => 0x912896e5 => 8
	i32 2458678730, ; 52: System.Net.Sockets.dll => 0x928c75ca => 26
	i32 2475788418, ; 53: Java.Interop.dll => 0x93918882 => 42
	i32 2484371297, ; 54: System.Net.ServicePoint => 0x94147f61 => 25
	i32 2570120770, ; 55: System.Text.Encodings.Web => 0x9930ee42 => 34
	i32 2665622720, ; 56: System.Drawing.Primitives => 0x9ee22cc0 => 11
	i32 2724373263, ; 57: System.Runtime.Numerics.dll => 0xa262a30f => 31
	i32 2735172069, ; 58: System.Threading.Channels => 0xa30769e5 => 37
	i32 2909740682, ; 59: System.Private.CoreLib => 0xad6f1e8a => 41
	i32 3038032645, ; 60: _Microsoft.Android.Resource.Designer.dll => 0xb514b305 => 0
	i32 3059408633, ; 61: Mono.Android.Runtime => 0xb65adef9 => 43
	i32 3059793426, ; 62: System.ComponentModel.Primitives => 0xb660be12 => 6
	i32 3103600923, ; 63: System.Formats.Asn1 => 0xb8fd311b => 13
	i32 3220365878, ; 64: System.Threading => 0xbff2e236 => 39
	i32 3316684772, ; 65: System.Net.Requests.dll => 0xc5b097e4 => 23
	i32 3358260929, ; 66: System.Text.Json => 0xc82afec1 => 35
	i32 3366347497, ; 67: Java.Interop => 0xc8a662e9 => 42
	i32 3471940407, ; 68: System.ComponentModel.TypeConverter.dll => 0xcef19b37 => 7
	i32 3476120550, ; 69: Mono.Android => 0xcf3163e6 => 44
	i32 3485117614, ; 70: System.Text.Json.dll => 0xcfbaacae => 35
	i32 3608519521, ; 71: System.Linq.dll => 0xd715a361 => 17
	i32 3660523487, ; 72: System.Net.NetworkInformation => 0xda2f27df => 21
	i32 3672681054, ; 73: Mono.Android.dll => 0xdae8aa5e => 44
	i32 3732100267, ; 74: System.Net.NameResolution => 0xde7354ab => 20
	i32 3748608112, ; 75: System.Diagnostics.DiagnosticSource => 0xdf6f3870 => 9
	i32 3792276235, ; 76: System.Collections.NonGeneric => 0xe2098b0b => 3
	i32 3802395368, ; 77: System.Collections.Specialized.dll => 0xe2a3f2e8 => 4
	i32 3823082795, ; 78: System.Security.Cryptography.dll => 0xe3df9d2b => 33
	i32 3849253459, ; 79: System.Runtime.InteropServices.dll => 0xe56ef253 => 30
	i32 3885497537, ; 80: System.Net.WebHeaderCollection.dll => 0xe797fcc1 => 27
	i32 3896106733, ; 81: System.Collections.Concurrent.dll => 0xe839deed => 2
	i32 3999900989, ; 82: VilaYacanto.Android => 0xee69a53d => 1
	i32 4003436829, ; 83: System.Diagnostics.Process.dll => 0xee9f991d => 10
	i32 4025784931, ; 84: System.Memory => 0xeff49a63 => 18
	i32 4073602200, ; 85: System.Threading.dll => 0xf2ce3c98 => 39
	i32 4099507663, ; 86: System.Drawing.dll => 0xf45985cf => 12
	i32 4100113165, ; 87: System.Private.Uri => 0xf462c30d => 29
	i32 4213026141, ; 88: System.Diagnostics.DiagnosticSource.dll => 0xfb1dad5d => 9
	i32 4274976490 ; 89: System.Runtime.Numerics => 0xfecef6ea => 31
], align 4

@assembly_image_cache_indices = dso_local local_unnamed_addr constant [90 x i32] [
	i32 21, ; 0
	i32 20, ; 1
	i32 38, ; 2
	i32 30, ; 3
	i32 37, ; 4
	i32 27, ; 5
	i32 16, ; 6
	i32 25, ; 7
	i32 38, ; 8
	i32 18, ; 9
	i32 0, ; 10
	i32 5, ; 11
	i32 40, ; 12
	i32 28, ; 13
	i32 34, ; 14
	i32 2, ; 15
	i32 24, ; 16
	i32 23, ; 17
	i32 16, ; 18
	i32 15, ; 19
	i32 29, ; 20
	i32 14, ; 21
	i32 6, ; 22
	i32 5, ; 23
	i32 12, ; 24
	i32 11, ; 25
	i32 7, ; 26
	i32 40, ; 27
	i32 10, ; 28
	i32 17, ; 29
	i32 13, ; 30
	i32 24, ; 31
	i32 15, ; 32
	i32 14, ; 33
	i32 36, ; 34
	i32 19, ; 35
	i32 36, ; 36
	i32 32, ; 37
	i32 22, ; 38
	i32 33, ; 39
	i32 43, ; 40
	i32 3, ; 41
	i32 32, ; 42
	i32 8, ; 43
	i32 4, ; 44
	i32 28, ; 45
	i32 19, ; 46
	i32 26, ; 47
	i32 41, ; 48
	i32 22, ; 49
	i32 1, ; 50
	i32 8, ; 51
	i32 26, ; 52
	i32 42, ; 53
	i32 25, ; 54
	i32 34, ; 55
	i32 11, ; 56
	i32 31, ; 57
	i32 37, ; 58
	i32 41, ; 59
	i32 0, ; 60
	i32 43, ; 61
	i32 6, ; 62
	i32 13, ; 63
	i32 39, ; 64
	i32 23, ; 65
	i32 35, ; 66
	i32 42, ; 67
	i32 7, ; 68
	i32 44, ; 69
	i32 35, ; 70
	i32 17, ; 71
	i32 21, ; 72
	i32 44, ; 73
	i32 20, ; 74
	i32 9, ; 75
	i32 3, ; 76
	i32 4, ; 77
	i32 33, ; 78
	i32 30, ; 79
	i32 27, ; 80
	i32 2, ; 81
	i32 1, ; 82
	i32 10, ; 83
	i32 18, ; 84
	i32 39, ; 85
	i32 12, ; 86
	i32 29, ; 87
	i32 9, ; 88
	i32 31 ; 89
], align 4

@marshal_methods_number_of_classes = dso_local local_unnamed_addr constant i32 0, align 4

@marshal_methods_class_cache = dso_local local_unnamed_addr global [0 x %struct.MarshalMethodsManagedClass] zeroinitializer, align 4

; Names of classes in which marshal methods reside
@mm_class_names = dso_local local_unnamed_addr constant [0 x ptr] zeroinitializer, align 4

@mm_method_names = dso_local local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		ptr @.MarshalMethodName.0_name; char* name
	} ; 0
], align 8

; get_function_pointer (uint32_t mono_image_index, uint32_t class_index, uint32_t method_token, void*& target_ptr)
@get_function_pointer = internal dso_local unnamed_addr global ptr null, align 4

; Functions

; Function attributes: "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nofree norecurse nosync nounwind "stack-protector-buffer-size"="8" uwtable willreturn
define void @xamarin_app_init(ptr nocapture noundef readnone %env, ptr noundef %fn) local_unnamed_addr #0
{
	%fnIsNull = icmp eq ptr %fn, null
	br i1 %fnIsNull, label %1, label %2

1: ; preds = %0
	%putsResult = call noundef i32 @puts(ptr @.str.0)
	call void @abort()
	unreachable 

2: ; preds = %1, %0
	store ptr %fn, ptr @get_function_pointer, align 4, !tbaa !3
	ret void
}

; Strings
@.str.0 = private unnamed_addr constant [40 x i8] c"get_function_pointer MUST be specified\0A\00", align 1

;MarshalMethodName
@.MarshalMethodName.0_name = private unnamed_addr constant [1 x i8] c"\00", align 1

; External functions

; Function attributes: "no-trapping-math"="true" noreturn nounwind "stack-protector-buffer-size"="8"
declare void @abort() local_unnamed_addr #2

; Function attributes: nofree nounwind
declare noundef i32 @puts(ptr noundef) local_unnamed_addr #1
attributes #0 = { "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nofree norecurse nosync nounwind "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-thumb-mode,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" uwtable willreturn }
attributes #1 = { nofree nounwind }
attributes #2 = { "no-trapping-math"="true" noreturn nounwind "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-thumb-mode,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" }

; Metadata
!llvm.module.flags = !{!0, !1, !7}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!"Xamarin.Android remotes/origin/release/8.0.4xx @ 82d8938cf80f6d5fa6c28529ddfbdb753d805ab4"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
!7 = !{i32 1, !"min_enum_size", i32 4}
