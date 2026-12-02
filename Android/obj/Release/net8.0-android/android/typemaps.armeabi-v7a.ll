; ModuleID = 'typemaps.armeabi-v7a.ll'
source_filename = "typemaps.armeabi-v7a.ll"
target datalayout = "e-m:e-p:32:32-Fi8-i64:64-v128:64:128-a:0:32-n32-S64"
target triple = "armv7-unknown-linux-android21"

%struct.TypeMapJava = type {
	i32, ; uint32_t module_index
	i32, ; uint32_t type_token_id
	i32 ; uint32_t java_name_index
}

%struct.TypeMapModule = type {
	[16 x i8], ; uint8_t module_uuid[16]
	i32, ; uint32_t entry_count
	i32, ; uint32_t duplicate_count
	ptr, ; TypeMapModuleEntry map
	ptr, ; TypeMapModuleEntry duplicate_map
	ptr, ; char* assembly_name
	ptr, ; MonoImage image
	i32, ; uint32_t java_name_width
	ptr ; uint8_t java_map
}

%struct.TypeMapModuleEntry = type {
	i32, ; uint32_t type_token_id
	i32 ; uint32_t java_map_index
}

@map_module_count = dso_local local_unnamed_addr constant i32 2, align 4

@java_type_count = dso_local local_unnamed_addr constant i32 209, align 4

; Managed modules map
@map_modules = dso_local local_unnamed_addr global [2 x %struct.TypeMapModule] [
	%struct.TypeMapModule {
		[16 x i8] c"%\84L\99:B\C0J\8A\A3.#\82s\08\AF", ; module_uuid: 994c8425-423a-4ac0-8aa3-2e23827308af
		i32 5, ; uint32_t entry_count (0x5)
		i32 0, ; uint32_t duplicate_count (0x0)
		ptr @module0_managed_to_java, ; TypeMapModuleEntry* map
		ptr null, ; TypeMapModuleEntry* duplicate_map
		ptr @.TypeMapModule.0_assembly_name, ; assembly_name: VilaYacanto.Android
		ptr null, ; MonoImage* image
		i32 0, ; uint32_t java_name_width (0x0)
		ptr null; uint8_t* java_map (0x0)
	}, ; 0
	%struct.TypeMapModule {
		[16 x i8] c"Ol<\A1\E0\F7.O\BA\B2\FB\5Ct\A1\1C\B5", ; module_uuid: a13c6c4f-f7e0-4f2e-bab2-fb5c74a11cb5
		i32 204, ; uint32_t entry_count (0xcc)
		i32 57, ; uint32_t duplicate_count (0x39)
		ptr @module1_managed_to_java, ; TypeMapModuleEntry* map
		ptr @module1_managed_to_java_duplicates, ; TypeMapModuleEntry* duplicate_map
		ptr @.TypeMapModule.1_assembly_name, ; assembly_name: Mono.Android
		ptr null, ; MonoImage* image
		i32 0, ; uint32_t java_name_width (0x0)
		ptr null; uint8_t* java_map (0x0)
	} ; 1
], align 4

; Java types name hashes
@map_java_hashes = dso_local local_unnamed_addr constant [209 x i32] [
	i32 9160146, ; 0: 0x8bc5d2 => android/provider/Settings$Secure
	i32 12341354, ; 1: 0xbc506a => java/lang/Object
	i32 32078366, ; 2: 0x1e97a1e => java/security/cert/Certificate
	i32 34115578, ; 3: 0x2088ffa => android/content/pm/PackageItemInfo
	i32 74282880, ; 4: 0x46d7780 => android/view/ViewGroup
	i32 101662729, ; 5: 0x60f4009 => crc643ed84fd1f1dfedcf/ApkInstallResultReceiver
	i32 118977103, ; 6: 0x717724f => android/util/DisplayMetrics
	i32 129006122, ; 7: 0x7b07a2a => android/graphics/PorterDuffXfermode
	i32 138171443, ; 8: 0x83c5433 => javax/net/ssl/SSLSessionContext
	i32 176697843, ; 9: 0xa8831f3 => java/lang/IllegalArgumentException
	i32 253705836, ; 10: 0xf1f3e6c => android/graphics/RadialGradient
	i32 262868253, ; 11: 0xfab0d1d => android/view/WindowInsets
	i32 269199815, ; 12: 0x100ba9c7 => javax/security/cert/X509Certificate
	i32 279693177, ; 13: 0x10abc779 => android/content/SharedPreferences$Editor
	i32 366534601, ; 14: 0x15d8dfc9 => android/view/ViewGroup$LayoutParams
	i32 393371378, ; 15: 0x17725ef2 => mono/java/lang/RunnableImplementor
	i32 412395228, ; 16: 0x1894a6dc => java/security/KeyStore$LoadStoreParameter
	i32 412771173, ; 17: 0x189a6365 => java/lang/Long
	i32 419359493, ; 18: 0x18feeb05 => java/util/Iterator
	i32 420482824, ; 19: 0x19100f08 => java/net/ConnectException
	i32 501733478, ; 20: 0x1de7d866 => android/view/ViewGroup$MarginLayoutParams
	i32 502350504, ; 21: 0x1df142a8 => android/content/pm/PackageInstaller$Session
	i32 531198748, ; 22: 0x1fa9731c => mono/android/runtime/OutputStreamAdapter
	i32 531317521, ; 23: 0x1fab4311 => crc643ed84fd1f1dfedcf/LicenseGateView
	i32 581097368, ; 24: 0x22a2d798 => java/nio/channels/FileChannel
	i32 584231583, ; 25: 0x22d2aa9f => java/lang/IllegalStateException
	i32 591810476, ; 26: 0x23464fac => android/os/Bundle
	i32 606085292, ; 27: 0x242020ac => java/io/Serializable
	i32 619060219, ; 28: 0x24e61bfb => java/net/URL
	i32 673156736, ; 29: 0x281f8e80 => android/media/SoundPool$Builder
	i32 692920175, ; 30: 0x294d1f6f => java/util/ArrayList
	i32 780408360, ; 31: 0x2e841628 => java/lang/CharSequence
	i32 780987551, ; 32: 0x2e8cec9f => java/io/PrintWriter
	i32 793918146, ; 33: 0x2f523ac2 => java/lang/Integer
	i32 806800039, ; 34: 0x3016caa7 => java/lang/Thread
	i32 815071630, ; 35: 0x3095018e => android/media/AudioAttributes$Builder
	i32 838682992, ; 36: 0x31fd4970 => java/lang/NullPointerException
	i32 839241204, ; 37: 0x3205cdf4 => android/widget/VideoView
	i32 857458217, ; 38: 0x331bc629 => android/content/res/AssetManager
	i32 864882745, ; 39: 0x338d1039 => android/graphics/Bitmap$Config
	i32 876646173, ; 40: 0x34408f1d => javax/net/ssl/TrustManager
	i32 885223365, ; 41: 0x34c36fc5 => android/content/ContentResolver
	i32 887802787, ; 42: 0x34eacba3 => java/security/KeyStore$Entry$Attribute
	i32 893363610, ; 43: 0x353fa59a => java/lang/Short
	i32 928674904, ; 44: 0x375a7458 => android/graphics/BitmapFactory
	i32 1018791985, ; 45: 0x3cb98831 => android/widget/EditText
	i32 1026507328, ; 46: 0x3d2f4240 => java/net/SocketAddress
	i32 1035992969, ; 47: 0x3dbfff89 => android/content/res/Resources
	i32 1062235695, ; 48: 0x3f506e2f => java/security/KeyStore$ProtectionParameter
	i32 1077629184, ; 49: 0x403b5100 => java/util/function/Consumer
	i32 1090939588, ; 50: 0x41066ac4 => javax/net/ssl/KeyManagerFactory
	i32 1102556300, ; 51: 0x41b7ac8c => android/provider/Settings$NameValueTable
	i32 1142011573, ; 52: 0x4411b6b5 => java/util/Enumeration
	i32 1195821077, ; 53: 0x4746c815 => android/net/Network
	i32 1201226558, ; 54: 0x4799433e => android/net/NetworkInfo
	i32 1213250374, ; 55: 0x4850bb46 => android/graphics/Xfermode
	i32 1227075600, ; 56: 0x4923b010 => javax/security/cert/Certificate
	i32 1229698105, ; 57: 0x494bb439 => javax/crypto/KeyGenerator
	i32 1270561450, ; 58: 0x4bbb3aaa => java/net/SocketTimeoutException
	i32 1298454265, ; 59: 0x4d64d6f9 => java/lang/Throwable
	i32 1323697755, ; 60: 0x4ee6065b => javax/net/ssl/SSLContext
	i32 1335098580, ; 61: 0x4f93fcd4 => java/util/Collection
	i32 1340347874, ; 62: 0x4fe415e2 => android/graphics/Paint
	i32 1340834341, ; 63: 0x4feb8225 => android/media/MediaPlayer$OnCompletionListener
	i32 1368421702, ; 64: 0x51907546 => java/lang/ClassCastException
	i32 1370891736, ; 65: 0x51b625d8 => android/graphics/PorterDuff$Mode
	i32 1373631042, ; 66: 0x51dff242 => javax/net/ssl/KeyManager
	i32 1415978247, ; 67: 0x54661d07 => android/content/pm/ApplicationInfo
	i32 1424548067, ; 68: 0x54e8e0e3 => android/graphics/BitmapFactory$Options
	i32 1425790689, ; 69: 0x54fbd6e1 => java/lang/SecurityException
	i32 1428048664, ; 70: 0x551e4b18 => java/net/HttpURLConnection
	i32 1429796945, ; 71: 0x5538f851 => android/graphics/RectF
	i32 1447309214, ; 72: 0x56442f9e => android/widget/LinearLayout$LayoutParams
	i32 1459844378, ; 73: 0x5703751a => android/widget/ProgressBar
	i32 1475682991, ; 74: 0x57f522af => java/util/HashMap
	i32 1476293262, ; 75: 0x57fe728e => javax/security/auth/Subject
	i32 1489594546, ; 76: 0x58c968b2 => java/nio/channels/spi/AbstractInterruptibleChannel
	i32 1506774891, ; 77: 0x59cf8f6b => android/widget/Button
	i32 1544613420, ; 78: 0x5c10ee2c => java/io/File
	i32 1548306256, ; 79: 0x5c494750 => android/view/WindowManager$LayoutParams
	i32 1553655567, ; 80: 0x5c9ae70f => android/graphics/LinearGradient
	i32 1573833883, ; 81: 0x5dcecc9b => android/app/AlertDialog
	i32 1586851388, ; 82: 0x5e956e3c => android/os/Handler
	i32 1637959351, ; 83: 0x61a146b7 => java/security/Principal
	i32 1644876130, ; 84: 0x620ad162 => android/graphics/Matrix
	i32 1646348278, ; 85: 0x622147f6 => android/view/View
	i32 1649695927, ; 86: 0x62545cb7 => java/lang/RuntimeException
	i32 1657134862, ; 87: 0x62c5df0e => java/lang/IndexOutOfBoundsException
	i32 1667745763, ; 88: 0x6367c7e3 => javax/crypto/Cipher
	i32 1680835779, ; 89: 0x642f84c3 => java/lang/Byte
	i32 1692718583, ; 90: 0x64e4d5f7 => android/view/WindowInsets$Type
	i32 1718265030, ; 91: 0x666aa4c6 => java/lang/Character
	i32 1740814247, ; 92: 0x67c2b7a7 => android/widget/FrameLayout
	i32 1755285137, ; 93: 0x689f8691 => java/util/Random
	i32 1758490869, ; 94: 0x68d070f5 => android/os/BaseBundle
	i32 1807220671, ; 95: 0x6bb7ffbf => android/view/View$OnClickListener
	i32 1851730788, ; 96: 0x6e5f2b64 => java/lang/Runnable
	i32 1852590865, ; 97: 0x6e6c4b11 => mono/android/media/MediaPlayer_OnErrorListenerImplementor
	i32 1859010077, ; 98: 0x6ece3e1d => android/widget/LinearLayout
	i32 1903884161, ; 99: 0x717af781 => android/graphics/Paint$Align
	i32 1944129628, ; 100: 0x73e1105c => java/io/OutputStream
	i32 1962126435, ; 101: 0x74f3ac63 => android/content/BroadcastReceiver
	i32 1985929388, ; 102: 0x765ee0ac => android/app/Activity
	i32 1987841337, ; 103: 0x767c0d39 => java/lang/Boolean
	i32 1999563224, ; 104: 0x772ee9d8 => android/graphics/drawable/GradientDrawable
	i32 2008064836, ; 105: 0x77b0a344 => android/content/Intent
	i32 2026619833, ; 106: 0x78cbc3b9 => android/widget/FrameLayout$LayoutParams
	i32 2027782872, ; 107: 0x78dd82d8 => android/view/ContextThemeWrapper
	i32 2036556174, ; 108: 0x7963618e => android/content/DialogInterface
	i32 2073337312, ; 109: 0x7b949de0 => android/app/AlertDialog$Builder
	i32 2079753938, ; 110: 0x7bf686d2 => android/content/IntentSender
	i32 2080685156, ; 111: 0x7c04bc64 => java/security/SecureRandom
	i32 2100694688, ; 112: 0x7d360ea0 => crc643ed84fd1f1dfedcf/ApkUpdateOverlayView
	i32 2100944957, ; 113: 0x7d39e03d => android/graphics/Path
	i32 2190244522, ; 114: 0x828c7aaa => java/security/Key
	i32 2269094561, ; 115: 0x873fa2a1 => java/net/UnknownServiceException
	i32 2270923754, ; 116: 0x875b8bea => java/net/Proxy$Type
	i32 2279117679, ; 117: 0x87d8936f => java/security/KeyStore$SecretKeyEntry
	i32 2284656609, ; 118: 0x882d17e1 => android/app/Application
	i32 2347399792, ; 119: 0x8bea7a70 => android/net/ConnectivityManager
	i32 2363729366, ; 120: 0x8ce3a5d6 => java/lang/Enum
	i32 2404057846, ; 121: 0x8f4b02f6 => android/app/PendingIntent
	i32 2405999645, ; 122: 0x8f68a41d => android/graphics/Shader
	i32 2411404453, ; 123: 0x8fbb1ca5 => java/lang/UnsupportedOperationException
	i32 2415973728, ; 124: 0x9000d560 => android/content/pm/PackageInstaller$SessionParams
	i32 2443438835, ; 125: 0x91a3eaf3 => java/net/SocketException
	i32 2532846927, ; 126: 0x96f82d4f => android/content/SharedPreferences$OnSharedPreferenceChangeListener
	i32 2558143838, ; 127: 0x987a2d5e => java/io/FileInputStream
	i32 2580434793, ; 128: 0x99ce4f69 => javax/crypto/spec/GCMParameterSpec
	i32 2637159311, ; 129: 0x9d2fdb8f => android/content/pm/PackageManager
	i32 2654672461, ; 130: 0x9e3b164d => java/io/InterruptedIOException
	i32 2663321095, ; 131: 0x9ebf0e07 => mono/java/lang/Runnable
	i32 2663462016, ; 132: 0x9ec13480 => mono/android/media/MediaPlayer_OnCompletionListenerImplementor
	i32 2664928003, ; 133: 0x9ed79303 => javax/net/ssl/HostnameVerifier
	i32 2681988174, ; 134: 0x9fdbe44e => android/view/MotionEvent
	i32 2687778660, ; 135: 0xa0343f64 => android/widget/TextView
	i32 2721599187, ; 136: 0xa2384ed3 => android/graphics/drawable/Drawable
	i32 2736049755, ; 137: 0xa314ce5b => javax/crypto/SecretKey
	i32 2762684487, ; 138: 0xa4ab3847 => java/lang/Float
	i32 2797926825, ; 139: 0xa6c4f9a9 => android/security/keystore/KeyGenParameterSpec$Builder
	i32 2815615939, ; 140: 0xa7d2e3c3 => android/os/Build
	i32 2821384185, ; 141: 0xa82ae7f9 => java/security/spec/AlgorithmParameterSpec
	i32 2836478263, ; 142: 0xa9113937 => android/widget/ScrollView
	i32 2872704101, ; 143: 0xab39fc65 => java/lang/System
	i32 2873107855, ; 144: 0xab40258f => android/content/pm/PackageInfo
	i32 2874673969, ; 145: 0xab580b31 => java/lang/StackTraceElement
	i32 2918613155, ; 146: 0xadf680a3 => android/content/DialogInterface$OnClickListener
	i32 2932874700, ; 147: 0xaed01dcc => android/view/InputEvent
	i32 2933762856, ; 148: 0xaeddab28 => android/util/AttributeSet
	i32 2937199795, ; 149: 0xaf121cb3 => android/view/DisplayCutout
	i32 2942792700, ; 150: 0xaf6773fc => java/lang/Exception
	i32 2983720033, ; 151: 0xb1d7f461 => mono/android/TypeManager
	i32 3032808825, ; 152: 0xb4c4fd79 => java/io/StringWriter
	i32 3104770329, ; 153: 0xb90f0919 => crc643ed84fd1f1dfedcf/MainActivity
	i32 3107783053, ; 154: 0xb93d018d => android/os/StatFs
	i32 3173414241, ; 155: 0xbd267561 => android/graphics/Path$Direction
	i32 3177318925, ; 156: 0xbd620a0d => android/media/MediaPlayer$OnErrorListener
	i32 3293983102, ; 157: 0xc456317e => android/graphics/Shader$TileMode
	i32 3300906352, ; 158: 0xc4bfd570 => javax/net/ssl/SSLSession
	i32 3319735188, ; 159: 0xc5df2394 => java/net/Proxy
	i32 3347458241, ; 160: 0xc78628c1 => android/graphics/Insets
	i32 3409419575, ; 161: 0xcb379d37 => javax/net/ssl/HttpsURLConnection
	i32 3423467887, ; 162: 0xcc0df96f => java/lang/Number
	i32 3430868172, ; 163: 0xcc7ee4cc => android/content/SharedPreferences
	i32 3519931621, ; 164: 0xd1cde4e5 => java/net/URLConnection
	i32 3549151004, ; 165: 0xd38bbf1c => android/provider/Settings
	i32 3576242387, ; 166: 0xd52920d3 => android/runtime/JavaProxyThrowable
	i32 3606188389, ; 167: 0xd6f21165 => crc643ed84fd1f1dfedcf/VilaYacantoAndroidView
	i32 3606704752, ; 168: 0xd6f9f270 => java/security/KeyStore$Entry
	i32 3630284820, ; 169: 0xd861c014 => android/media/MediaPlayer
	i32 3666243682, ; 170: 0xda867062 => java/lang/String
	i32 3669061717, ; 171: 0xdab17055 => java/net/InetSocketAddress
	i32 3683323802, ; 172: 0xdb8b0f9a => mono/android/runtime/JavaObject
	i32 3701331277, ; 173: 0xdc9dd54d => android/graphics/Paint$Style
	i32 3702230909, ; 174: 0xdcab8f7d => java/lang/Double
	i32 3715861037, ; 175: 0xdd7b8a2d => android/os/Build$VERSION
	i32 3722843854, ; 176: 0xdde616ce => javax/net/SocketFactory
	i32 3726680736, ; 177: 0xde20a2a0 => java/net/ProtocolException
	i32 3759929762, ; 178: 0xe01bf9a2 => android/graphics/Bitmap
	i32 3763853270, ; 179: 0xe057d7d6 => android/view/Window
	i32 3778705802, ; 180: 0xe13a798a => android/content/pm/PackageInstaller
	i32 3823421666, ; 181: 0xe3e4c8e2 => android/net/Uri
	i32 3872825215, ; 182: 0xe6d69f7f => android/graphics/ColorFilter
	i32 3882570516, ; 183: 0xe76b5314 => java/lang/Class
	i32 3900328001, ; 184: 0xe87a4841 => android/graphics/Typeface
	i32 3900581163, ; 185: 0xe87e252b => java/io/InputStream
	i32 3912451735, ; 186: 0xe9334697 => java/security/KeyStore
	i32 3920921908, ; 187: 0xe9b48534 => android/net/NetworkCapabilities
	i32 3931120197, ; 188: 0xea502245 => mono/android/content/DialogInterface_OnClickListenerImplementor
	i32 3933245259, ; 189: 0xea708f4b => android/graphics/Rect
	i32 3960999444, ; 190: 0xec180e14 => android/widget/Toast
	i32 3969984744, ; 191: 0xeca128e8 => mono/android/runtime/InputStreamAdapter
	i32 3975001277, ; 192: 0xecedb4bd => javax/net/ssl/SSLSocketFactory
	i32 3975543734, ; 193: 0xecf5fbb6 => android/security/keystore/KeyGenParameterSpec
	i32 3993327007, ; 194: 0xee05559f => android/content/ContextWrapper
	i32 3995406185, ; 195: 0xee250f69 => android/graphics/Canvas
	i32 4020308495, ; 196: 0xefa10a0f => java/lang/Error
	i32 4030673356, ; 197: 0xf03f31cc => android/app/Dialog
	i32 4051772911, ; 198: 0xf18125ef => android/content/Context
	i32 4085114189, ; 199: 0xf37de54d => android/view/SurfaceView
	i32 4087837470, ; 200: 0xf3a7731e => android/media/SoundPool
	i32 4098107575, ; 201: 0xf44428b7 => mono/android/view/View_OnClickListenerImplementor
	i32 4101363546, ; 202: 0xf475d75a => java/io/Writer
	i32 4118878202, ; 203: 0xf58117fa => android/os/Looper
	i32 4148593869, ; 204: 0xf74684cd => javax/net/ssl/TrustManagerFactory
	i32 4157808693, ; 205: 0xf7d32035 => java/io/IOException
	i32 4232707919, ; 206: 0xfc49ff4f => java/util/HashSet
	i32 4271127433, ; 207: 0xfe943b89 => android/graphics/PorterDuff
	i32 4276122596 ; 208: 0xfee073e4 => android/media/AudioAttributes
], align 4

@module0_managed_to_java = internal dso_local constant [5 x %struct.TypeMapModuleEntry] [
	%struct.TypeMapModuleEntry {
		i32 33554753, ; uint32_t type_token_id (0x2000141)
		i32 112; uint32_t java_map_index (0x70)
	}, ; 0
	%struct.TypeMapModuleEntry {
		i32 33554754, ; uint32_t type_token_id (0x2000142)
		i32 23; uint32_t java_map_index (0x17)
	}, ; 1
	%struct.TypeMapModuleEntry {
		i32 33554755, ; uint32_t type_token_id (0x2000143)
		i32 153; uint32_t java_map_index (0x99)
	}, ; 2
	%struct.TypeMapModuleEntry {
		i32 33554756, ; uint32_t type_token_id (0x2000144)
		i32 5; uint32_t java_map_index (0x5)
	}, ; 3
	%struct.TypeMapModuleEntry {
		i32 33554757, ; uint32_t type_token_id (0x2000145)
		i32 167; uint32_t java_map_index (0xa7)
	} ; 4
], align 4

@module1_managed_to_java = internal dso_local constant [204 x %struct.TypeMapModuleEntry] [
	%struct.TypeMapModuleEntry {
		i32 33554541, ; uint32_t type_token_id (0x200006d)
		i32 56; uint32_t java_map_index (0x38)
	}, ; 0
	%struct.TypeMapModuleEntry {
		i32 33554543, ; uint32_t type_token_id (0x200006f)
		i32 12; uint32_t java_map_index (0xc)
	}, ; 1
	%struct.TypeMapModuleEntry {
		i32 33554545, ; uint32_t type_token_id (0x2000071)
		i32 75; uint32_t java_map_index (0x4b)
	}, ; 2
	%struct.TypeMapModuleEntry {
		i32 33554546, ; uint32_t type_token_id (0x2000072)
		i32 176; uint32_t java_map_index (0xb0)
	}, ; 3
	%struct.TypeMapModuleEntry {
		i32 33554548, ; uint32_t type_token_id (0x2000074)
		i32 161; uint32_t java_map_index (0xa1)
	}, ; 4
	%struct.TypeMapModuleEntry {
		i32 33554550, ; uint32_t type_token_id (0x2000076)
		i32 133; uint32_t java_map_index (0x85)
	}, ; 5
	%struct.TypeMapModuleEntry {
		i32 33554552, ; uint32_t type_token_id (0x2000078)
		i32 66; uint32_t java_map_index (0x42)
	}, ; 6
	%struct.TypeMapModuleEntry {
		i32 33554554, ; uint32_t type_token_id (0x200007a)
		i32 158; uint32_t java_map_index (0x9e)
	}, ; 7
	%struct.TypeMapModuleEntry {
		i32 33554556, ; uint32_t type_token_id (0x200007c)
		i32 8; uint32_t java_map_index (0x8)
	}, ; 8
	%struct.TypeMapModuleEntry {
		i32 33554558, ; uint32_t type_token_id (0x200007e)
		i32 40; uint32_t java_map_index (0x28)
	}, ; 9
	%struct.TypeMapModuleEntry {
		i32 33554560, ; uint32_t type_token_id (0x2000080)
		i32 50; uint32_t java_map_index (0x32)
	}, ; 10
	%struct.TypeMapModuleEntry {
		i32 33554561, ; uint32_t type_token_id (0x2000081)
		i32 60; uint32_t java_map_index (0x3c)
	}, ; 11
	%struct.TypeMapModuleEntry {
		i32 33554562, ; uint32_t type_token_id (0x2000082)
		i32 192; uint32_t java_map_index (0xc0)
	}, ; 12
	%struct.TypeMapModuleEntry {
		i32 33554564, ; uint32_t type_token_id (0x2000084)
		i32 204; uint32_t java_map_index (0xcc)
	}, ; 13
	%struct.TypeMapModuleEntry {
		i32 33554565, ; uint32_t type_token_id (0x2000085)
		i32 88; uint32_t java_map_index (0x58)
	}, ; 14
	%struct.TypeMapModuleEntry {
		i32 33554566, ; uint32_t type_token_id (0x2000086)
		i32 137; uint32_t java_map_index (0x89)
	}, ; 15
	%struct.TypeMapModuleEntry {
		i32 33554568, ; uint32_t type_token_id (0x2000088)
		i32 57; uint32_t java_map_index (0x39)
	}, ; 16
	%struct.TypeMapModuleEntry {
		i32 33554570, ; uint32_t type_token_id (0x200008a)
		i32 128; uint32_t java_map_index (0x80)
	}, ; 17
	%struct.TypeMapModuleEntry {
		i32 33554571, ; uint32_t type_token_id (0x200008b)
		i32 77; uint32_t java_map_index (0x4d)
	}, ; 18
	%struct.TypeMapModuleEntry {
		i32 33554572, ; uint32_t type_token_id (0x200008c)
		i32 45; uint32_t java_map_index (0x2d)
	}, ; 19
	%struct.TypeMapModuleEntry {
		i32 33554573, ; uint32_t type_token_id (0x200008d)
		i32 92; uint32_t java_map_index (0x5c)
	}, ; 20
	%struct.TypeMapModuleEntry {
		i32 33554574, ; uint32_t type_token_id (0x200008e)
		i32 106; uint32_t java_map_index (0x6a)
	}, ; 21
	%struct.TypeMapModuleEntry {
		i32 33554575, ; uint32_t type_token_id (0x200008f)
		i32 98; uint32_t java_map_index (0x62)
	}, ; 22
	%struct.TypeMapModuleEntry {
		i32 33554576, ; uint32_t type_token_id (0x2000090)
		i32 72; uint32_t java_map_index (0x48)
	}, ; 23
	%struct.TypeMapModuleEntry {
		i32 33554577, ; uint32_t type_token_id (0x2000091)
		i32 73; uint32_t java_map_index (0x49)
	}, ; 24
	%struct.TypeMapModuleEntry {
		i32 33554578, ; uint32_t type_token_id (0x2000092)
		i32 142; uint32_t java_map_index (0x8e)
	}, ; 25
	%struct.TypeMapModuleEntry {
		i32 33554579, ; uint32_t type_token_id (0x2000093)
		i32 135; uint32_t java_map_index (0x87)
	}, ; 26
	%struct.TypeMapModuleEntry {
		i32 33554580, ; uint32_t type_token_id (0x2000094)
		i32 190; uint32_t java_map_index (0xbe)
	}, ; 27
	%struct.TypeMapModuleEntry {
		i32 33554581, ; uint32_t type_token_id (0x2000095)
		i32 37; uint32_t java_map_index (0x25)
	}, ; 28
	%struct.TypeMapModuleEntry {
		i32 33554589, ; uint32_t type_token_id (0x200009d)
		i32 6; uint32_t java_map_index (0x6)
	}, ; 29
	%struct.TypeMapModuleEntry {
		i32 33554590, ; uint32_t type_token_id (0x200009e)
		i32 148; uint32_t java_map_index (0x94)
	}, ; 30
	%struct.TypeMapModuleEntry {
		i32 33554594, ; uint32_t type_token_id (0x20000a2)
		i32 193; uint32_t java_map_index (0xc1)
	}, ; 31
	%struct.TypeMapModuleEntry {
		i32 33554595, ; uint32_t type_token_id (0x20000a3)
		i32 139; uint32_t java_map_index (0x8b)
	}, ; 32
	%struct.TypeMapModuleEntry {
		i32 33554597, ; uint32_t type_token_id (0x20000a5)
		i32 165; uint32_t java_map_index (0xa5)
	}, ; 33
	%struct.TypeMapModuleEntry {
		i32 33554598, ; uint32_t type_token_id (0x20000a6)
		i32 51; uint32_t java_map_index (0x33)
	}, ; 34
	%struct.TypeMapModuleEntry {
		i32 33554599, ; uint32_t type_token_id (0x20000a7)
		i32 0; uint32_t java_map_index (0x0)
	}, ; 35
	%struct.TypeMapModuleEntry {
		i32 33554600, ; uint32_t type_token_id (0x20000a8)
		i32 94; uint32_t java_map_index (0x5e)
	}, ; 36
	%struct.TypeMapModuleEntry {
		i32 33554601, ; uint32_t type_token_id (0x20000a9)
		i32 140; uint32_t java_map_index (0x8c)
	}, ; 37
	%struct.TypeMapModuleEntry {
		i32 33554602, ; uint32_t type_token_id (0x20000aa)
		i32 175; uint32_t java_map_index (0xaf)
	}, ; 38
	%struct.TypeMapModuleEntry {
		i32 33554603, ; uint32_t type_token_id (0x20000ab)
		i32 26; uint32_t java_map_index (0x1a)
	}, ; 39
	%struct.TypeMapModuleEntry {
		i32 33554604, ; uint32_t type_token_id (0x20000ac)
		i32 82; uint32_t java_map_index (0x52)
	}, ; 40
	%struct.TypeMapModuleEntry {
		i32 33554605, ; uint32_t type_token_id (0x20000ad)
		i32 203; uint32_t java_map_index (0xcb)
	}, ; 41
	%struct.TypeMapModuleEntry {
		i32 33554606, ; uint32_t type_token_id (0x20000ae)
		i32 154; uint32_t java_map_index (0x9a)
	}, ; 42
	%struct.TypeMapModuleEntry {
		i32 33554608, ; uint32_t type_token_id (0x20000b0)
		i32 119; uint32_t java_map_index (0x77)
	}, ; 43
	%struct.TypeMapModuleEntry {
		i32 33554609, ; uint32_t type_token_id (0x20000b1)
		i32 53; uint32_t java_map_index (0x35)
	}, ; 44
	%struct.TypeMapModuleEntry {
		i32 33554610, ; uint32_t type_token_id (0x20000b2)
		i32 187; uint32_t java_map_index (0xbb)
	}, ; 45
	%struct.TypeMapModuleEntry {
		i32 33554611, ; uint32_t type_token_id (0x20000b3)
		i32 54; uint32_t java_map_index (0x36)
	}, ; 46
	%struct.TypeMapModuleEntry {
		i32 33554612, ; uint32_t type_token_id (0x20000b4)
		i32 181; uint32_t java_map_index (0xb5)
	}, ; 47
	%struct.TypeMapModuleEntry {
		i32 33554615, ; uint32_t type_token_id (0x20000b7)
		i32 208; uint32_t java_map_index (0xd0)
	}, ; 48
	%struct.TypeMapModuleEntry {
		i32 33554616, ; uint32_t type_token_id (0x20000b8)
		i32 35; uint32_t java_map_index (0x23)
	}, ; 49
	%struct.TypeMapModuleEntry {
		i32 33554617, ; uint32_t type_token_id (0x20000b9)
		i32 169; uint32_t java_map_index (0xa9)
	}, ; 50
	%struct.TypeMapModuleEntry {
		i32 33554618, ; uint32_t type_token_id (0x20000ba)
		i32 63; uint32_t java_map_index (0x3f)
	}, ; 51
	%struct.TypeMapModuleEntry {
		i32 33554620, ; uint32_t type_token_id (0x20000bc)
		i32 132; uint32_t java_map_index (0x84)
	}, ; 52
	%struct.TypeMapModuleEntry {
		i32 33554621, ; uint32_t type_token_id (0x20000bd)
		i32 156; uint32_t java_map_index (0x9c)
	}, ; 53
	%struct.TypeMapModuleEntry {
		i32 33554624, ; uint32_t type_token_id (0x20000c0)
		i32 97; uint32_t java_map_index (0x61)
	}, ; 54
	%struct.TypeMapModuleEntry {
		i32 33554625, ; uint32_t type_token_id (0x20000c1)
		i32 200; uint32_t java_map_index (0xc8)
	}, ; 55
	%struct.TypeMapModuleEntry {
		i32 33554626, ; uint32_t type_token_id (0x20000c2)
		i32 29; uint32_t java_map_index (0x1d)
	}, ; 56
	%struct.TypeMapModuleEntry {
		i32 33554631, ; uint32_t type_token_id (0x20000c7)
		i32 102; uint32_t java_map_index (0x66)
	}, ; 57
	%struct.TypeMapModuleEntry {
		i32 33554632, ; uint32_t type_token_id (0x20000c8)
		i32 81; uint32_t java_map_index (0x51)
	}, ; 58
	%struct.TypeMapModuleEntry {
		i32 33554633, ; uint32_t type_token_id (0x20000c9)
		i32 109; uint32_t java_map_index (0x6d)
	}, ; 59
	%struct.TypeMapModuleEntry {
		i32 33554634, ; uint32_t type_token_id (0x20000ca)
		i32 118; uint32_t java_map_index (0x76)
	}, ; 60
	%struct.TypeMapModuleEntry {
		i32 33554635, ; uint32_t type_token_id (0x20000cb)
		i32 197; uint32_t java_map_index (0xc5)
	}, ; 61
	%struct.TypeMapModuleEntry {
		i32 33554636, ; uint32_t type_token_id (0x20000cc)
		i32 121; uint32_t java_map_index (0x79)
	}, ; 62
	%struct.TypeMapModuleEntry {
		i32 33554642, ; uint32_t type_token_id (0x20000d2)
		i32 79; uint32_t java_map_index (0x4f)
	}, ; 63
	%struct.TypeMapModuleEntry {
		i32 33554643, ; uint32_t type_token_id (0x20000d3)
		i32 107; uint32_t java_map_index (0x6b)
	}, ; 64
	%struct.TypeMapModuleEntry {
		i32 33554644, ; uint32_t type_token_id (0x20000d4)
		i32 149; uint32_t java_map_index (0x95)
	}, ; 65
	%struct.TypeMapModuleEntry {
		i32 33554645, ; uint32_t type_token_id (0x20000d5)
		i32 147; uint32_t java_map_index (0x93)
	}, ; 66
	%struct.TypeMapModuleEntry {
		i32 33554647, ; uint32_t type_token_id (0x20000d7)
		i32 134; uint32_t java_map_index (0x86)
	}, ; 67
	%struct.TypeMapModuleEntry {
		i32 33554648, ; uint32_t type_token_id (0x20000d8)
		i32 199; uint32_t java_map_index (0xc7)
	}, ; 68
	%struct.TypeMapModuleEntry {
		i32 33554649, ; uint32_t type_token_id (0x20000d9)
		i32 85; uint32_t java_map_index (0x55)
	}, ; 69
	%struct.TypeMapModuleEntry {
		i32 33554650, ; uint32_t type_token_id (0x20000da)
		i32 95; uint32_t java_map_index (0x5f)
	}, ; 70
	%struct.TypeMapModuleEntry {
		i32 33554652, ; uint32_t type_token_id (0x20000dc)
		i32 201; uint32_t java_map_index (0xc9)
	}, ; 71
	%struct.TypeMapModuleEntry {
		i32 33554656, ; uint32_t type_token_id (0x20000e0)
		i32 4; uint32_t java_map_index (0x4)
	}, ; 72
	%struct.TypeMapModuleEntry {
		i32 33554657, ; uint32_t type_token_id (0x20000e1)
		i32 14; uint32_t java_map_index (0xe)
	}, ; 73
	%struct.TypeMapModuleEntry {
		i32 33554658, ; uint32_t type_token_id (0x20000e2)
		i32 20; uint32_t java_map_index (0x14)
	}, ; 74
	%struct.TypeMapModuleEntry {
		i32 33554660, ; uint32_t type_token_id (0x20000e4)
		i32 179; uint32_t java_map_index (0xb3)
	}, ; 75
	%struct.TypeMapModuleEntry {
		i32 33554662, ; uint32_t type_token_id (0x20000e6)
		i32 11; uint32_t java_map_index (0xb)
	}, ; 76
	%struct.TypeMapModuleEntry {
		i32 33554663, ; uint32_t type_token_id (0x20000e7)
		i32 90; uint32_t java_map_index (0x5a)
	}, ; 77
	%struct.TypeMapModuleEntry {
		i32 33554691, ; uint32_t type_token_id (0x2000103)
		i32 191; uint32_t java_map_index (0xbf)
	}, ; 78
	%struct.TypeMapModuleEntry {
		i32 33554693, ; uint32_t type_token_id (0x2000105)
		i32 61; uint32_t java_map_index (0x3d)
	}, ; 79
	%struct.TypeMapModuleEntry {
		i32 33554695, ; uint32_t type_token_id (0x2000107)
		i32 74; uint32_t java_map_index (0x4a)
	}, ; 80
	%struct.TypeMapModuleEntry {
		i32 33554704, ; uint32_t type_token_id (0x2000110)
		i32 30; uint32_t java_map_index (0x1e)
	}, ; 81
	%struct.TypeMapModuleEntry {
		i32 33554706, ; uint32_t type_token_id (0x2000112)
		i32 172; uint32_t java_map_index (0xac)
	}, ; 82
	%struct.TypeMapModuleEntry {
		i32 33554707, ; uint32_t type_token_id (0x2000113)
		i32 166; uint32_t java_map_index (0xa6)
	}, ; 83
	%struct.TypeMapModuleEntry {
		i32 33554708, ; uint32_t type_token_id (0x2000114)
		i32 206; uint32_t java_map_index (0xce)
	}, ; 84
	%struct.TypeMapModuleEntry {
		i32 33554720, ; uint32_t type_token_id (0x2000120)
		i32 22; uint32_t java_map_index (0x16)
	}, ; 85
	%struct.TypeMapModuleEntry {
		i32 33554728, ; uint32_t type_token_id (0x2000128)
		i32 178; uint32_t java_map_index (0xb2)
	}, ; 86
	%struct.TypeMapModuleEntry {
		i32 33554729, ; uint32_t type_token_id (0x2000129)
		i32 39; uint32_t java_map_index (0x27)
	}, ; 87
	%struct.TypeMapModuleEntry {
		i32 33554730, ; uint32_t type_token_id (0x200012a)
		i32 44; uint32_t java_map_index (0x2c)
	}, ; 88
	%struct.TypeMapModuleEntry {
		i32 33554731, ; uint32_t type_token_id (0x200012b)
		i32 68; uint32_t java_map_index (0x44)
	}, ; 89
	%struct.TypeMapModuleEntry {
		i32 33554732, ; uint32_t type_token_id (0x200012c)
		i32 195; uint32_t java_map_index (0xc3)
	}, ; 90
	%struct.TypeMapModuleEntry {
		i32 33554733, ; uint32_t type_token_id (0x200012d)
		i32 182; uint32_t java_map_index (0xb6)
	}, ; 91
	%struct.TypeMapModuleEntry {
		i32 33554734, ; uint32_t type_token_id (0x200012e)
		i32 160; uint32_t java_map_index (0xa0)
	}, ; 92
	%struct.TypeMapModuleEntry {
		i32 33554735, ; uint32_t type_token_id (0x200012f)
		i32 80; uint32_t java_map_index (0x50)
	}, ; 93
	%struct.TypeMapModuleEntry {
		i32 33554736, ; uint32_t type_token_id (0x2000130)
		i32 84; uint32_t java_map_index (0x54)
	}, ; 94
	%struct.TypeMapModuleEntry {
		i32 33554737, ; uint32_t type_token_id (0x2000131)
		i32 62; uint32_t java_map_index (0x3e)
	}, ; 95
	%struct.TypeMapModuleEntry {
		i32 33554738, ; uint32_t type_token_id (0x2000132)
		i32 99; uint32_t java_map_index (0x63)
	}, ; 96
	%struct.TypeMapModuleEntry {
		i32 33554739, ; uint32_t type_token_id (0x2000133)
		i32 173; uint32_t java_map_index (0xad)
	}, ; 97
	%struct.TypeMapModuleEntry {
		i32 33554740, ; uint32_t type_token_id (0x2000134)
		i32 113; uint32_t java_map_index (0x71)
	}, ; 98
	%struct.TypeMapModuleEntry {
		i32 33554741, ; uint32_t type_token_id (0x2000135)
		i32 155; uint32_t java_map_index (0x9b)
	}, ; 99
	%struct.TypeMapModuleEntry {
		i32 33554742, ; uint32_t type_token_id (0x2000136)
		i32 207; uint32_t java_map_index (0xcf)
	}, ; 100
	%struct.TypeMapModuleEntry {
		i32 33554743, ; uint32_t type_token_id (0x2000137)
		i32 65; uint32_t java_map_index (0x41)
	}, ; 101
	%struct.TypeMapModuleEntry {
		i32 33554744, ; uint32_t type_token_id (0x2000138)
		i32 7; uint32_t java_map_index (0x7)
	}, ; 102
	%struct.TypeMapModuleEntry {
		i32 33554745, ; uint32_t type_token_id (0x2000139)
		i32 10; uint32_t java_map_index (0xa)
	}, ; 103
	%struct.TypeMapModuleEntry {
		i32 33554746, ; uint32_t type_token_id (0x200013a)
		i32 189; uint32_t java_map_index (0xbd)
	}, ; 104
	%struct.TypeMapModuleEntry {
		i32 33554747, ; uint32_t type_token_id (0x200013b)
		i32 71; uint32_t java_map_index (0x47)
	}, ; 105
	%struct.TypeMapModuleEntry {
		i32 33554748, ; uint32_t type_token_id (0x200013c)
		i32 122; uint32_t java_map_index (0x7a)
	}, ; 106
	%struct.TypeMapModuleEntry {
		i32 33554749, ; uint32_t type_token_id (0x200013d)
		i32 157; uint32_t java_map_index (0x9d)
	}, ; 107
	%struct.TypeMapModuleEntry {
		i32 33554750, ; uint32_t type_token_id (0x200013e)
		i32 184; uint32_t java_map_index (0xb8)
	}, ; 108
	%struct.TypeMapModuleEntry {
		i32 33554751, ; uint32_t type_token_id (0x200013f)
		i32 55; uint32_t java_map_index (0x37)
	}, ; 109
	%struct.TypeMapModuleEntry {
		i32 33554755, ; uint32_t type_token_id (0x2000143)
		i32 136; uint32_t java_map_index (0x88)
	}, ; 110
	%struct.TypeMapModuleEntry {
		i32 33554757, ; uint32_t type_token_id (0x2000145)
		i32 104; uint32_t java_map_index (0x68)
	}, ; 111
	%struct.TypeMapModuleEntry {
		i32 33554759, ; uint32_t type_token_id (0x2000147)
		i32 101; uint32_t java_map_index (0x65)
	}, ; 112
	%struct.TypeMapModuleEntry {
		i32 33554761, ; uint32_t type_token_id (0x2000149)
		i32 41; uint32_t java_map_index (0x29)
	}, ; 113
	%struct.TypeMapModuleEntry {
		i32 33554763, ; uint32_t type_token_id (0x200014b)
		i32 198; uint32_t java_map_index (0xc6)
	}, ; 114
	%struct.TypeMapModuleEntry {
		i32 33554765, ; uint32_t type_token_id (0x200014d)
		i32 194; uint32_t java_map_index (0xc2)
	}, ; 115
	%struct.TypeMapModuleEntry {
		i32 33554766, ; uint32_t type_token_id (0x200014e)
		i32 146; uint32_t java_map_index (0x92)
	}, ; 116
	%struct.TypeMapModuleEntry {
		i32 33554769, ; uint32_t type_token_id (0x2000151)
		i32 188; uint32_t java_map_index (0xbc)
	}, ; 117
	%struct.TypeMapModuleEntry {
		i32 33554770, ; uint32_t type_token_id (0x2000152)
		i32 108; uint32_t java_map_index (0x6c)
	}, ; 118
	%struct.TypeMapModuleEntry {
		i32 33554772, ; uint32_t type_token_id (0x2000154)
		i32 105; uint32_t java_map_index (0x69)
	}, ; 119
	%struct.TypeMapModuleEntry {
		i32 33554773, ; uint32_t type_token_id (0x2000155)
		i32 110; uint32_t java_map_index (0x6e)
	}, ; 120
	%struct.TypeMapModuleEntry {
		i32 33554774, ; uint32_t type_token_id (0x2000156)
		i32 13; uint32_t java_map_index (0xd)
	}, ; 121
	%struct.TypeMapModuleEntry {
		i32 33554776, ; uint32_t type_token_id (0x2000158)
		i32 126; uint32_t java_map_index (0x7e)
	}, ; 122
	%struct.TypeMapModuleEntry {
		i32 33554778, ; uint32_t type_token_id (0x200015a)
		i32 163; uint32_t java_map_index (0xa3)
	}, ; 123
	%struct.TypeMapModuleEntry {
		i32 33554782, ; uint32_t type_token_id (0x200015e)
		i32 38; uint32_t java_map_index (0x26)
	}, ; 124
	%struct.TypeMapModuleEntry {
		i32 33554783, ; uint32_t type_token_id (0x200015f)
		i32 47; uint32_t java_map_index (0x2f)
	}, ; 125
	%struct.TypeMapModuleEntry {
		i32 33554784, ; uint32_t type_token_id (0x2000160)
		i32 129; uint32_t java_map_index (0x81)
	}, ; 126
	%struct.TypeMapModuleEntry {
		i32 33554785, ; uint32_t type_token_id (0x2000161)
		i32 67; uint32_t java_map_index (0x43)
	}, ; 127
	%struct.TypeMapModuleEntry {
		i32 33554786, ; uint32_t type_token_id (0x2000162)
		i32 144; uint32_t java_map_index (0x90)
	}, ; 128
	%struct.TypeMapModuleEntry {
		i32 33554787, ; uint32_t type_token_id (0x2000163)
		i32 180; uint32_t java_map_index (0xb4)
	}, ; 129
	%struct.TypeMapModuleEntry {
		i32 33554788, ; uint32_t type_token_id (0x2000164)
		i32 21; uint32_t java_map_index (0x15)
	}, ; 130
	%struct.TypeMapModuleEntry {
		i32 33554789, ; uint32_t type_token_id (0x2000165)
		i32 124; uint32_t java_map_index (0x7c)
	}, ; 131
	%struct.TypeMapModuleEntry {
		i32 33554790, ; uint32_t type_token_id (0x2000166)
		i32 3; uint32_t java_map_index (0x3)
	}, ; 132
	%struct.TypeMapModuleEntry {
		i32 33554796, ; uint32_t type_token_id (0x200016c)
		i32 52; uint32_t java_map_index (0x34)
	}, ; 133
	%struct.TypeMapModuleEntry {
		i32 33554798, ; uint32_t type_token_id (0x200016e)
		i32 18; uint32_t java_map_index (0x12)
	}, ; 134
	%struct.TypeMapModuleEntry {
		i32 33554800, ; uint32_t type_token_id (0x2000170)
		i32 93; uint32_t java_map_index (0x5d)
	}, ; 135
	%struct.TypeMapModuleEntry {
		i32 33554801, ; uint32_t type_token_id (0x2000171)
		i32 49; uint32_t java_map_index (0x31)
	}, ; 136
	%struct.TypeMapModuleEntry {
		i32 33554803, ; uint32_t type_token_id (0x2000173)
		i32 114; uint32_t java_map_index (0x72)
	}, ; 137
	%struct.TypeMapModuleEntry {
		i32 33554805, ; uint32_t type_token_id (0x2000175)
		i32 83; uint32_t java_map_index (0x53)
	}, ; 138
	%struct.TypeMapModuleEntry {
		i32 33554807, ; uint32_t type_token_id (0x2000177)
		i32 186; uint32_t java_map_index (0xba)
	}, ; 139
	%struct.TypeMapModuleEntry {
		i32 33554808, ; uint32_t type_token_id (0x2000178)
		i32 42; uint32_t java_map_index (0x2a)
	}, ; 140
	%struct.TypeMapModuleEntry {
		i32 33554810, ; uint32_t type_token_id (0x200017a)
		i32 168; uint32_t java_map_index (0xa8)
	}, ; 141
	%struct.TypeMapModuleEntry {
		i32 33554812, ; uint32_t type_token_id (0x200017c)
		i32 16; uint32_t java_map_index (0x10)
	}, ; 142
	%struct.TypeMapModuleEntry {
		i32 33554814, ; uint32_t type_token_id (0x200017e)
		i32 48; uint32_t java_map_index (0x30)
	}, ; 143
	%struct.TypeMapModuleEntry {
		i32 33554816, ; uint32_t type_token_id (0x2000180)
		i32 117; uint32_t java_map_index (0x75)
	}, ; 144
	%struct.TypeMapModuleEntry {
		i32 33554817, ; uint32_t type_token_id (0x2000181)
		i32 111; uint32_t java_map_index (0x6f)
	}, ; 145
	%struct.TypeMapModuleEntry {
		i32 33554818, ; uint32_t type_token_id (0x2000182)
		i32 141; uint32_t java_map_index (0x8d)
	}, ; 146
	%struct.TypeMapModuleEntry {
		i32 33554820, ; uint32_t type_token_id (0x2000184)
		i32 2; uint32_t java_map_index (0x2)
	}, ; 147
	%struct.TypeMapModuleEntry {
		i32 33554822, ; uint32_t type_token_id (0x2000186)
		i32 24; uint32_t java_map_index (0x18)
	}, ; 148
	%struct.TypeMapModuleEntry {
		i32 33554824, ; uint32_t type_token_id (0x2000188)
		i32 76; uint32_t java_map_index (0x4c)
	}, ; 149
	%struct.TypeMapModuleEntry {
		i32 33554826, ; uint32_t type_token_id (0x200018a)
		i32 19; uint32_t java_map_index (0x13)
	}, ; 150
	%struct.TypeMapModuleEntry {
		i32 33554827, ; uint32_t type_token_id (0x200018b)
		i32 70; uint32_t java_map_index (0x46)
	}, ; 151
	%struct.TypeMapModuleEntry {
		i32 33554829, ; uint32_t type_token_id (0x200018d)
		i32 171; uint32_t java_map_index (0xab)
	}, ; 152
	%struct.TypeMapModuleEntry {
		i32 33554830, ; uint32_t type_token_id (0x200018e)
		i32 177; uint32_t java_map_index (0xb1)
	}, ; 153
	%struct.TypeMapModuleEntry {
		i32 33554831, ; uint32_t type_token_id (0x200018f)
		i32 159; uint32_t java_map_index (0x9f)
	}, ; 154
	%struct.TypeMapModuleEntry {
		i32 33554832, ; uint32_t type_token_id (0x2000190)
		i32 116; uint32_t java_map_index (0x74)
	}, ; 155
	%struct.TypeMapModuleEntry {
		i32 33554833, ; uint32_t type_token_id (0x2000191)
		i32 46; uint32_t java_map_index (0x2e)
	}, ; 156
	%struct.TypeMapModuleEntry {
		i32 33554835, ; uint32_t type_token_id (0x2000193)
		i32 125; uint32_t java_map_index (0x7d)
	}, ; 157
	%struct.TypeMapModuleEntry {
		i32 33554836, ; uint32_t type_token_id (0x2000194)
		i32 58; uint32_t java_map_index (0x3a)
	}, ; 158
	%struct.TypeMapModuleEntry {
		i32 33554837, ; uint32_t type_token_id (0x2000195)
		i32 115; uint32_t java_map_index (0x73)
	}, ; 159
	%struct.TypeMapModuleEntry {
		i32 33554838, ; uint32_t type_token_id (0x2000196)
		i32 28; uint32_t java_map_index (0x1c)
	}, ; 160
	%struct.TypeMapModuleEntry {
		i32 33554839, ; uint32_t type_token_id (0x2000197)
		i32 164; uint32_t java_map_index (0xa4)
	}, ; 161
	%struct.TypeMapModuleEntry {
		i32 33554842, ; uint32_t type_token_id (0x200019a)
		i32 78; uint32_t java_map_index (0x4e)
	}, ; 162
	%struct.TypeMapModuleEntry {
		i32 33554843, ; uint32_t type_token_id (0x200019b)
		i32 127; uint32_t java_map_index (0x7f)
	}, ; 163
	%struct.TypeMapModuleEntry {
		i32 33554844, ; uint32_t type_token_id (0x200019c)
		i32 185; uint32_t java_map_index (0xb9)
	}, ; 164
	%struct.TypeMapModuleEntry {
		i32 33554846, ; uint32_t type_token_id (0x200019e)
		i32 130; uint32_t java_map_index (0x82)
	}, ; 165
	%struct.TypeMapModuleEntry {
		i32 33554847, ; uint32_t type_token_id (0x200019f)
		i32 205; uint32_t java_map_index (0xcd)
	}, ; 166
	%struct.TypeMapModuleEntry {
		i32 33554848, ; uint32_t type_token_id (0x20001a0)
		i32 27; uint32_t java_map_index (0x1b)
	}, ; 167
	%struct.TypeMapModuleEntry {
		i32 33554850, ; uint32_t type_token_id (0x20001a2)
		i32 100; uint32_t java_map_index (0x64)
	}, ; 168
	%struct.TypeMapModuleEntry {
		i32 33554852, ; uint32_t type_token_id (0x20001a4)
		i32 32; uint32_t java_map_index (0x20)
	}, ; 169
	%struct.TypeMapModuleEntry {
		i32 33554853, ; uint32_t type_token_id (0x20001a5)
		i32 152; uint32_t java_map_index (0x98)
	}, ; 170
	%struct.TypeMapModuleEntry {
		i32 33554854, ; uint32_t type_token_id (0x20001a6)
		i32 202; uint32_t java_map_index (0xca)
	}, ; 171
	%struct.TypeMapModuleEntry {
		i32 33554856, ; uint32_t type_token_id (0x20001a8)
		i32 103; uint32_t java_map_index (0x67)
	}, ; 172
	%struct.TypeMapModuleEntry {
		i32 33554857, ; uint32_t type_token_id (0x20001a9)
		i32 89; uint32_t java_map_index (0x59)
	}, ; 173
	%struct.TypeMapModuleEntry {
		i32 33554858, ; uint32_t type_token_id (0x20001aa)
		i32 91; uint32_t java_map_index (0x5b)
	}, ; 174
	%struct.TypeMapModuleEntry {
		i32 33554859, ; uint32_t type_token_id (0x20001ab)
		i32 183; uint32_t java_map_index (0xb7)
	}, ; 175
	%struct.TypeMapModuleEntry {
		i32 33554860, ; uint32_t type_token_id (0x20001ac)
		i32 64; uint32_t java_map_index (0x40)
	}, ; 176
	%struct.TypeMapModuleEntry {
		i32 33554861, ; uint32_t type_token_id (0x20001ad)
		i32 174; uint32_t java_map_index (0xae)
	}, ; 177
	%struct.TypeMapModuleEntry {
		i32 33554862, ; uint32_t type_token_id (0x20001ae)
		i32 120; uint32_t java_map_index (0x78)
	}, ; 178
	%struct.TypeMapModuleEntry {
		i32 33554864, ; uint32_t type_token_id (0x20001b0)
		i32 196; uint32_t java_map_index (0xc4)
	}, ; 179
	%struct.TypeMapModuleEntry {
		i32 33554865, ; uint32_t type_token_id (0x20001b1)
		i32 150; uint32_t java_map_index (0x96)
	}, ; 180
	%struct.TypeMapModuleEntry {
		i32 33554866, ; uint32_t type_token_id (0x20001b2)
		i32 138; uint32_t java_map_index (0x8a)
	}, ; 181
	%struct.TypeMapModuleEntry {
		i32 33554867, ; uint32_t type_token_id (0x20001b3)
		i32 31; uint32_t java_map_index (0x1f)
	}, ; 182
	%struct.TypeMapModuleEntry {
		i32 33554870, ; uint32_t type_token_id (0x20001b6)
		i32 9; uint32_t java_map_index (0x9)
	}, ; 183
	%struct.TypeMapModuleEntry {
		i32 33554871, ; uint32_t type_token_id (0x20001b7)
		i32 25; uint32_t java_map_index (0x19)
	}, ; 184
	%struct.TypeMapModuleEntry {
		i32 33554872, ; uint32_t type_token_id (0x20001b8)
		i32 87; uint32_t java_map_index (0x57)
	}, ; 185
	%struct.TypeMapModuleEntry {
		i32 33554873, ; uint32_t type_token_id (0x20001b9)
		i32 33; uint32_t java_map_index (0x21)
	}, ; 186
	%struct.TypeMapModuleEntry {
		i32 33554874, ; uint32_t type_token_id (0x20001ba)
		i32 96; uint32_t java_map_index (0x60)
	}, ; 187
	%struct.TypeMapModuleEntry {
		i32 33554876, ; uint32_t type_token_id (0x20001bc)
		i32 143; uint32_t java_map_index (0x8f)
	}, ; 188
	%struct.TypeMapModuleEntry {
		i32 33554877, ; uint32_t type_token_id (0x20001bd)
		i32 17; uint32_t java_map_index (0x11)
	}, ; 189
	%struct.TypeMapModuleEntry {
		i32 33554878, ; uint32_t type_token_id (0x20001be)
		i32 36; uint32_t java_map_index (0x24)
	}, ; 190
	%struct.TypeMapModuleEntry {
		i32 33554879, ; uint32_t type_token_id (0x20001bf)
		i32 162; uint32_t java_map_index (0xa2)
	}, ; 191
	%struct.TypeMapModuleEntry {
		i32 33554881, ; uint32_t type_token_id (0x20001c1)
		i32 1; uint32_t java_map_index (0x1)
	}, ; 192
	%struct.TypeMapModuleEntry {
		i32 33554882, ; uint32_t type_token_id (0x20001c2)
		i32 86; uint32_t java_map_index (0x56)
	}, ; 193
	%struct.TypeMapModuleEntry {
		i32 33554883, ; uint32_t type_token_id (0x20001c3)
		i32 69; uint32_t java_map_index (0x45)
	}, ; 194
	%struct.TypeMapModuleEntry {
		i32 33554884, ; uint32_t type_token_id (0x20001c4)
		i32 43; uint32_t java_map_index (0x2b)
	}, ; 195
	%struct.TypeMapModuleEntry {
		i32 33554885, ; uint32_t type_token_id (0x20001c5)
		i32 145; uint32_t java_map_index (0x91)
	}, ; 196
	%struct.TypeMapModuleEntry {
		i32 33554886, ; uint32_t type_token_id (0x20001c6)
		i32 170; uint32_t java_map_index (0xaa)
	}, ; 197
	%struct.TypeMapModuleEntry {
		i32 33554888, ; uint32_t type_token_id (0x20001c8)
		i32 34; uint32_t java_map_index (0x22)
	}, ; 198
	%struct.TypeMapModuleEntry {
		i32 33554889, ; uint32_t type_token_id (0x20001c9)
		i32 15; uint32_t java_map_index (0xf)
	}, ; 199
	%struct.TypeMapModuleEntry {
		i32 33554890, ; uint32_t type_token_id (0x20001ca)
		i32 59; uint32_t java_map_index (0x3b)
	}, ; 200
	%struct.TypeMapModuleEntry {
		i32 33554891, ; uint32_t type_token_id (0x20001cb)
		i32 123; uint32_t java_map_index (0x7b)
	}, ; 201
	%struct.TypeMapModuleEntry {
		i32 33554892, ; uint32_t type_token_id (0x20001cc)
		i32 131; uint32_t java_map_index (0x83)
	}, ; 202
	%struct.TypeMapModuleEntry {
		i32 33554907, ; uint32_t type_token_id (0x20001db)
		i32 151; uint32_t java_map_index (0x97)
	} ; 203
], align 4

@module1_managed_to_java_duplicates = internal dso_local constant [57 x %struct.TypeMapModuleEntry] [
	%struct.TypeMapModuleEntry {
		i32 33554542, ; uint32_t type_token_id (0x200006e)
		i32 56; uint32_t java_map_index (0x38)
	}, ; 0
	%struct.TypeMapModuleEntry {
		i32 33554544, ; uint32_t type_token_id (0x2000070)
		i32 12; uint32_t java_map_index (0xc)
	}, ; 1
	%struct.TypeMapModuleEntry {
		i32 33554547, ; uint32_t type_token_id (0x2000073)
		i32 176; uint32_t java_map_index (0xb0)
	}, ; 2
	%struct.TypeMapModuleEntry {
		i32 33554549, ; uint32_t type_token_id (0x2000075)
		i32 161; uint32_t java_map_index (0xa1)
	}, ; 3
	%struct.TypeMapModuleEntry {
		i32 33554551, ; uint32_t type_token_id (0x2000077)
		i32 133; uint32_t java_map_index (0x85)
	}, ; 4
	%struct.TypeMapModuleEntry {
		i32 33554553, ; uint32_t type_token_id (0x2000079)
		i32 66; uint32_t java_map_index (0x42)
	}, ; 5
	%struct.TypeMapModuleEntry {
		i32 33554555, ; uint32_t type_token_id (0x200007b)
		i32 158; uint32_t java_map_index (0x9e)
	}, ; 6
	%struct.TypeMapModuleEntry {
		i32 33554557, ; uint32_t type_token_id (0x200007d)
		i32 8; uint32_t java_map_index (0x8)
	}, ; 7
	%struct.TypeMapModuleEntry {
		i32 33554559, ; uint32_t type_token_id (0x200007f)
		i32 40; uint32_t java_map_index (0x28)
	}, ; 8
	%struct.TypeMapModuleEntry {
		i32 33554563, ; uint32_t type_token_id (0x2000083)
		i32 192; uint32_t java_map_index (0xc0)
	}, ; 9
	%struct.TypeMapModuleEntry {
		i32 33554567, ; uint32_t type_token_id (0x2000087)
		i32 137; uint32_t java_map_index (0x89)
	}, ; 10
	%struct.TypeMapModuleEntry {
		i32 33554591, ; uint32_t type_token_id (0x200009f)
		i32 148; uint32_t java_map_index (0x94)
	}, ; 11
	%struct.TypeMapModuleEntry {
		i32 33554613, ; uint32_t type_token_id (0x20000b5)
		i32 181; uint32_t java_map_index (0xb5)
	}, ; 12
	%struct.TypeMapModuleEntry {
		i32 33554619, ; uint32_t type_token_id (0x20000bb)
		i32 63; uint32_t java_map_index (0x3f)
	}, ; 13
	%struct.TypeMapModuleEntry {
		i32 33554622, ; uint32_t type_token_id (0x20000be)
		i32 156; uint32_t java_map_index (0x9c)
	}, ; 14
	%struct.TypeMapModuleEntry {
		i32 33554646, ; uint32_t type_token_id (0x20000d6)
		i32 147; uint32_t java_map_index (0x93)
	}, ; 15
	%struct.TypeMapModuleEntry {
		i32 33554651, ; uint32_t type_token_id (0x20000db)
		i32 95; uint32_t java_map_index (0x5f)
	}, ; 16
	%struct.TypeMapModuleEntry {
		i32 33554659, ; uint32_t type_token_id (0x20000e3)
		i32 4; uint32_t java_map_index (0x4)
	}, ; 17
	%struct.TypeMapModuleEntry {
		i32 33554661, ; uint32_t type_token_id (0x20000e5)
		i32 179; uint32_t java_map_index (0xb3)
	}, ; 18
	%struct.TypeMapModuleEntry {
		i32 33554694, ; uint32_t type_token_id (0x2000106)
		i32 61; uint32_t java_map_index (0x3d)
	}, ; 19
	%struct.TypeMapModuleEntry {
		i32 33554700, ; uint32_t type_token_id (0x200010c)
		i32 74; uint32_t java_map_index (0x4a)
	}, ; 20
	%struct.TypeMapModuleEntry {
		i32 33554705, ; uint32_t type_token_id (0x2000111)
		i32 30; uint32_t java_map_index (0x1e)
	}, ; 21
	%struct.TypeMapModuleEntry {
		i32 33554709, ; uint32_t type_token_id (0x2000115)
		i32 206; uint32_t java_map_index (0xce)
	}, ; 22
	%struct.TypeMapModuleEntry {
		i32 33554756, ; uint32_t type_token_id (0x2000144)
		i32 136; uint32_t java_map_index (0x88)
	}, ; 23
	%struct.TypeMapModuleEntry {
		i32 33554760, ; uint32_t type_token_id (0x2000148)
		i32 101; uint32_t java_map_index (0x65)
	}, ; 24
	%struct.TypeMapModuleEntry {
		i32 33554762, ; uint32_t type_token_id (0x200014a)
		i32 41; uint32_t java_map_index (0x29)
	}, ; 25
	%struct.TypeMapModuleEntry {
		i32 33554764, ; uint32_t type_token_id (0x200014c)
		i32 198; uint32_t java_map_index (0xc6)
	}, ; 26
	%struct.TypeMapModuleEntry {
		i32 33554767, ; uint32_t type_token_id (0x200014f)
		i32 146; uint32_t java_map_index (0x92)
	}, ; 27
	%struct.TypeMapModuleEntry {
		i32 33554771, ; uint32_t type_token_id (0x2000153)
		i32 108; uint32_t java_map_index (0x6c)
	}, ; 28
	%struct.TypeMapModuleEntry {
		i32 33554775, ; uint32_t type_token_id (0x2000157)
		i32 13; uint32_t java_map_index (0xd)
	}, ; 29
	%struct.TypeMapModuleEntry {
		i32 33554777, ; uint32_t type_token_id (0x2000159)
		i32 126; uint32_t java_map_index (0x7e)
	}, ; 30
	%struct.TypeMapModuleEntry {
		i32 33554779, ; uint32_t type_token_id (0x200015b)
		i32 163; uint32_t java_map_index (0xa3)
	}, ; 31
	%struct.TypeMapModuleEntry {
		i32 33554791, ; uint32_t type_token_id (0x2000167)
		i32 129; uint32_t java_map_index (0x81)
	}, ; 32
	%struct.TypeMapModuleEntry {
		i32 33554797, ; uint32_t type_token_id (0x200016d)
		i32 52; uint32_t java_map_index (0x34)
	}, ; 33
	%struct.TypeMapModuleEntry {
		i32 33554799, ; uint32_t type_token_id (0x200016f)
		i32 18; uint32_t java_map_index (0x12)
	}, ; 34
	%struct.TypeMapModuleEntry {
		i32 33554802, ; uint32_t type_token_id (0x2000172)
		i32 49; uint32_t java_map_index (0x31)
	}, ; 35
	%struct.TypeMapModuleEntry {
		i32 33554804, ; uint32_t type_token_id (0x2000174)
		i32 114; uint32_t java_map_index (0x72)
	}, ; 36
	%struct.TypeMapModuleEntry {
		i32 33554806, ; uint32_t type_token_id (0x2000176)
		i32 83; uint32_t java_map_index (0x53)
	}, ; 37
	%struct.TypeMapModuleEntry {
		i32 33554809, ; uint32_t type_token_id (0x2000179)
		i32 42; uint32_t java_map_index (0x2a)
	}, ; 38
	%struct.TypeMapModuleEntry {
		i32 33554811, ; uint32_t type_token_id (0x200017b)
		i32 168; uint32_t java_map_index (0xa8)
	}, ; 39
	%struct.TypeMapModuleEntry {
		i32 33554813, ; uint32_t type_token_id (0x200017d)
		i32 16; uint32_t java_map_index (0x10)
	}, ; 40
	%struct.TypeMapModuleEntry {
		i32 33554815, ; uint32_t type_token_id (0x200017f)
		i32 48; uint32_t java_map_index (0x30)
	}, ; 41
	%struct.TypeMapModuleEntry {
		i32 33554819, ; uint32_t type_token_id (0x2000183)
		i32 141; uint32_t java_map_index (0x8d)
	}, ; 42
	%struct.TypeMapModuleEntry {
		i32 33554821, ; uint32_t type_token_id (0x2000185)
		i32 2; uint32_t java_map_index (0x2)
	}, ; 43
	%struct.TypeMapModuleEntry {
		i32 33554823, ; uint32_t type_token_id (0x2000187)
		i32 24; uint32_t java_map_index (0x18)
	}, ; 44
	%struct.TypeMapModuleEntry {
		i32 33554825, ; uint32_t type_token_id (0x2000189)
		i32 76; uint32_t java_map_index (0x4c)
	}, ; 45
	%struct.TypeMapModuleEntry {
		i32 33554828, ; uint32_t type_token_id (0x200018c)
		i32 70; uint32_t java_map_index (0x46)
	}, ; 46
	%struct.TypeMapModuleEntry {
		i32 33554834, ; uint32_t type_token_id (0x2000192)
		i32 46; uint32_t java_map_index (0x2e)
	}, ; 47
	%struct.TypeMapModuleEntry {
		i32 33554840, ; uint32_t type_token_id (0x2000198)
		i32 164; uint32_t java_map_index (0xa4)
	}, ; 48
	%struct.TypeMapModuleEntry {
		i32 33554845, ; uint32_t type_token_id (0x200019d)
		i32 185; uint32_t java_map_index (0xb9)
	}, ; 49
	%struct.TypeMapModuleEntry {
		i32 33554849, ; uint32_t type_token_id (0x20001a1)
		i32 27; uint32_t java_map_index (0x1b)
	}, ; 50
	%struct.TypeMapModuleEntry {
		i32 33554851, ; uint32_t type_token_id (0x20001a3)
		i32 100; uint32_t java_map_index (0x64)
	}, ; 51
	%struct.TypeMapModuleEntry {
		i32 33554855, ; uint32_t type_token_id (0x20001a7)
		i32 202; uint32_t java_map_index (0xca)
	}, ; 52
	%struct.TypeMapModuleEntry {
		i32 33554863, ; uint32_t type_token_id (0x20001af)
		i32 120; uint32_t java_map_index (0x78)
	}, ; 53
	%struct.TypeMapModuleEntry {
		i32 33554868, ; uint32_t type_token_id (0x20001b4)
		i32 31; uint32_t java_map_index (0x1f)
	}, ; 54
	%struct.TypeMapModuleEntry {
		i32 33554875, ; uint32_t type_token_id (0x20001bb)
		i32 96; uint32_t java_map_index (0x60)
	}, ; 55
	%struct.TypeMapModuleEntry {
		i32 33554880, ; uint32_t type_token_id (0x20001c0)
		i32 162; uint32_t java_map_index (0xa2)
	} ; 56
], align 4

; Java to managed map
@map_java = dso_local local_unnamed_addr constant [209 x %struct.TypeMapJava] [
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554599, ; uint32_t type_token_id (0x20000a7)
		i32 40; uint32_t java_name_index (0x28)
	}, ; 0
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554881, ; uint32_t type_token_id (0x20001c1)
		i32 197; uint32_t java_name_index (0xc5)
	}, ; 1
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554820, ; uint32_t type_token_id (0x2000184)
		i32 152; uint32_t java_name_index (0x98)
	}, ; 2
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554790, ; uint32_t type_token_id (0x2000166)
		i32 137; uint32_t java_name_index (0x89)
	}, ; 3
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554656, ; uint32_t type_token_id (0x20000e0)
		i32 77; uint32_t java_name_index (0x4d)
	}, ; 4
	%struct.TypeMapJava {
		i32 0, ; uint32_t module_index (0x0)
		i32 33554756, ; uint32_t type_token_id (0x2000144)
		i32 3; uint32_t java_name_index (0x3)
	}, ; 5
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554589, ; uint32_t type_token_id (0x200009d)
		i32 34; uint32_t java_name_index (0x22)
	}, ; 6
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554744, ; uint32_t type_token_id (0x2000138)
		i32 107; uint32_t java_name_index (0x6b)
	}, ; 7
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 13; uint32_t java_name_index (0xd)
	}, ; 8
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554870, ; uint32_t type_token_id (0x20001b6)
		i32 188; uint32_t java_name_index (0xbc)
	}, ; 9
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554745, ; uint32_t type_token_id (0x2000139)
		i32 108; uint32_t java_name_index (0x6c)
	}, ; 10
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554662, ; uint32_t type_token_id (0x20000e6)
		i32 81; uint32_t java_name_index (0x51)
	}, ; 11
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554543, ; uint32_t type_token_id (0x200006f)
		i32 6; uint32_t java_name_index (0x6)
	}, ; 12
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 126; uint32_t java_name_index (0x7e)
	}, ; 13
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554657, ; uint32_t type_token_id (0x20000e1)
		i32 78; uint32_t java_name_index (0x4e)
	}, ; 14
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554889, ; uint32_t type_token_id (0x20001c9)
		i32 204; uint32_t java_name_index (0xcc)
	}, ; 15
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 147; uint32_t java_name_index (0x93)
	}, ; 16
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554877, ; uint32_t type_token_id (0x20001bd)
		i32 194; uint32_t java_name_index (0xc2)
	}, ; 17
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 139; uint32_t java_name_index (0x8b)
	}, ; 18
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554826, ; uint32_t type_token_id (0x200018a)
		i32 155; uint32_t java_name_index (0x9b)
	}, ; 19
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554658, ; uint32_t type_token_id (0x20000e2)
		i32 79; uint32_t java_name_index (0x4f)
	}, ; 20
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554788, ; uint32_t type_token_id (0x2000164)
		i32 135; uint32_t java_name_index (0x87)
	}, ; 21
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554720, ; uint32_t type_token_id (0x2000120)
		i32 90; uint32_t java_name_index (0x5a)
	}, ; 22
	%struct.TypeMapJava {
		i32 0, ; uint32_t module_index (0x0)
		i32 33554754, ; uint32_t type_token_id (0x2000142)
		i32 1; uint32_t java_name_index (0x1)
	}, ; 23
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554822, ; uint32_t type_token_id (0x2000186)
		i32 153; uint32_t java_name_index (0x99)
	}, ; 24
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554871, ; uint32_t type_token_id (0x20001b7)
		i32 189; uint32_t java_name_index (0xbd)
	}, ; 25
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554603, ; uint32_t type_token_id (0x20000ab)
		i32 44; uint32_t java_name_index (0x2c)
	}, ; 26
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 172; uint32_t java_name_index (0xac)
	}, ; 27
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554838, ; uint32_t type_token_id (0x2000196)
		i32 165; uint32_t java_name_index (0xa5)
	}, ; 28
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554626, ; uint32_t type_token_id (0x20000c2)
		i32 61; uint32_t java_name_index (0x3d)
	}, ; 29
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554704, ; uint32_t type_token_id (0x2000110)
		i32 86; uint32_t java_name_index (0x56)
	}, ; 30
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 187; uint32_t java_name_index (0xbb)
	}, ; 31
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554852, ; uint32_t type_token_id (0x20001a4)
		i32 174; uint32_t java_name_index (0xae)
	}, ; 32
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554873, ; uint32_t type_token_id (0x20001b9)
		i32 191; uint32_t java_name_index (0xbf)
	}, ; 33
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554888, ; uint32_t type_token_id (0x20001c8)
		i32 203; uint32_t java_name_index (0xcb)
	}, ; 34
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554616, ; uint32_t type_token_id (0x20000b8)
		i32 54; uint32_t java_name_index (0x36)
	}, ; 35
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554878, ; uint32_t type_token_id (0x20001be)
		i32 195; uint32_t java_name_index (0xc3)
	}, ; 36
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554581, ; uint32_t type_token_id (0x2000095)
		i32 33; uint32_t java_name_index (0x21)
	}, ; 37
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554782, ; uint32_t type_token_id (0x200015e)
		i32 129; uint32_t java_name_index (0x81)
	}, ; 38
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554729, ; uint32_t type_token_id (0x2000129)
		i32 92; uint32_t java_name_index (0x5c)
	}, ; 39
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 14; uint32_t java_name_index (0xe)
	}, ; 40
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554761, ; uint32_t type_token_id (0x2000149)
		i32 118; uint32_t java_name_index (0x76)
	}, ; 41
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 145; uint32_t java_name_index (0x91)
	}, ; 42
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554884, ; uint32_t type_token_id (0x20001c4)
		i32 200; uint32_t java_name_index (0xc8)
	}, ; 43
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554730, ; uint32_t type_token_id (0x200012a)
		i32 93; uint32_t java_name_index (0x5d)
	}, ; 44
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554572, ; uint32_t type_token_id (0x200008c)
		i32 24; uint32_t java_name_index (0x18)
	}, ; 45
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554833, ; uint32_t type_token_id (0x2000191)
		i32 161; uint32_t java_name_index (0xa1)
	}, ; 46
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554783, ; uint32_t type_token_id (0x200015f)
		i32 130; uint32_t java_name_index (0x82)
	}, ; 47
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 148; uint32_t java_name_index (0x94)
	}, ; 48
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 141; uint32_t java_name_index (0x8d)
	}, ; 49
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554560, ; uint32_t type_token_id (0x2000080)
		i32 15; uint32_t java_name_index (0xf)
	}, ; 50
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554598, ; uint32_t type_token_id (0x20000a6)
		i32 39; uint32_t java_name_index (0x27)
	}, ; 51
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 138; uint32_t java_name_index (0x8a)
	}, ; 52
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554609, ; uint32_t type_token_id (0x20000b1)
		i32 49; uint32_t java_name_index (0x31)
	}, ; 53
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554611, ; uint32_t type_token_id (0x20000b3)
		i32 51; uint32_t java_name_index (0x33)
	}, ; 54
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554751, ; uint32_t type_token_id (0x200013f)
		i32 114; uint32_t java_name_index (0x72)
	}, ; 55
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554541, ; uint32_t type_token_id (0x200006d)
		i32 5; uint32_t java_name_index (0x5)
	}, ; 56
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554568, ; uint32_t type_token_id (0x2000088)
		i32 21; uint32_t java_name_index (0x15)
	}, ; 57
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554836, ; uint32_t type_token_id (0x2000194)
		i32 163; uint32_t java_name_index (0xa3)
	}, ; 58
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554890, ; uint32_t type_token_id (0x20001ca)
		i32 205; uint32_t java_name_index (0xcd)
	}, ; 59
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554561, ; uint32_t type_token_id (0x2000081)
		i32 16; uint32_t java_name_index (0x10)
	}, ; 60
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554693, ; uint32_t type_token_id (0x2000105)
		i32 84; uint32_t java_name_index (0x54)
	}, ; 61
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554737, ; uint32_t type_token_id (0x2000131)
		i32 100; uint32_t java_name_index (0x64)
	}, ; 62
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 56; uint32_t java_name_index (0x38)
	}, ; 63
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554860, ; uint32_t type_token_id (0x20001ac)
		i32 181; uint32_t java_name_index (0xb5)
	}, ; 64
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554743, ; uint32_t type_token_id (0x2000137)
		i32 106; uint32_t java_name_index (0x6a)
	}, ; 65
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 11; uint32_t java_name_index (0xb)
	}, ; 66
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554785, ; uint32_t type_token_id (0x2000161)
		i32 132; uint32_t java_name_index (0x84)
	}, ; 67
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554731, ; uint32_t type_token_id (0x200012b)
		i32 94; uint32_t java_name_index (0x5e)
	}, ; 68
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554883, ; uint32_t type_token_id (0x20001c3)
		i32 199; uint32_t java_name_index (0xc7)
	}, ; 69
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554827, ; uint32_t type_token_id (0x200018b)
		i32 156; uint32_t java_name_index (0x9c)
	}, ; 70
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554747, ; uint32_t type_token_id (0x200013b)
		i32 110; uint32_t java_name_index (0x6e)
	}, ; 71
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554576, ; uint32_t type_token_id (0x2000090)
		i32 28; uint32_t java_name_index (0x1c)
	}, ; 72
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554577, ; uint32_t type_token_id (0x2000091)
		i32 29; uint32_t java_name_index (0x1d)
	}, ; 73
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554695, ; uint32_t type_token_id (0x2000107)
		i32 85; uint32_t java_name_index (0x55)
	}, ; 74
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554545, ; uint32_t type_token_id (0x2000071)
		i32 7; uint32_t java_name_index (0x7)
	}, ; 75
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554824, ; uint32_t type_token_id (0x2000188)
		i32 154; uint32_t java_name_index (0x9a)
	}, ; 76
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554571, ; uint32_t type_token_id (0x200008b)
		i32 23; uint32_t java_name_index (0x17)
	}, ; 77
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554842, ; uint32_t type_token_id (0x200019a)
		i32 167; uint32_t java_name_index (0xa7)
	}, ; 78
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554642, ; uint32_t type_token_id (0x20000d2)
		i32 68; uint32_t java_name_index (0x44)
	}, ; 79
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554735, ; uint32_t type_token_id (0x200012f)
		i32 98; uint32_t java_name_index (0x62)
	}, ; 80
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554632, ; uint32_t type_token_id (0x20000c8)
		i32 63; uint32_t java_name_index (0x3f)
	}, ; 81
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554604, ; uint32_t type_token_id (0x20000ac)
		i32 45; uint32_t java_name_index (0x2d)
	}, ; 82
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 143; uint32_t java_name_index (0x8f)
	}, ; 83
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554736, ; uint32_t type_token_id (0x2000130)
		i32 99; uint32_t java_name_index (0x63)
	}, ; 84
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554649, ; uint32_t type_token_id (0x20000d9)
		i32 74; uint32_t java_name_index (0x4a)
	}, ; 85
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554882, ; uint32_t type_token_id (0x20001c2)
		i32 198; uint32_t java_name_index (0xc6)
	}, ; 86
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554872, ; uint32_t type_token_id (0x20001b8)
		i32 190; uint32_t java_name_index (0xbe)
	}, ; 87
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554565, ; uint32_t type_token_id (0x2000085)
		i32 19; uint32_t java_name_index (0x13)
	}, ; 88
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554857, ; uint32_t type_token_id (0x20001a9)
		i32 178; uint32_t java_name_index (0xb2)
	}, ; 89
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554663, ; uint32_t type_token_id (0x20000e7)
		i32 82; uint32_t java_name_index (0x52)
	}, ; 90
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554858, ; uint32_t type_token_id (0x20001aa)
		i32 179; uint32_t java_name_index (0xb3)
	}, ; 91
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554573, ; uint32_t type_token_id (0x200008d)
		i32 25; uint32_t java_name_index (0x19)
	}, ; 92
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554800, ; uint32_t type_token_id (0x2000170)
		i32 140; uint32_t java_name_index (0x8c)
	}, ; 93
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554600, ; uint32_t type_token_id (0x20000a8)
		i32 41; uint32_t java_name_index (0x29)
	}, ; 94
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 75; uint32_t java_name_index (0x4b)
	}, ; 95
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 192; uint32_t java_name_index (0xc0)
	}, ; 96
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554624, ; uint32_t type_token_id (0x20000c0)
		i32 59; uint32_t java_name_index (0x3b)
	}, ; 97
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554575, ; uint32_t type_token_id (0x200008f)
		i32 27; uint32_t java_name_index (0x1b)
	}, ; 98
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554738, ; uint32_t type_token_id (0x2000132)
		i32 101; uint32_t java_name_index (0x65)
	}, ; 99
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554850, ; uint32_t type_token_id (0x20001a2)
		i32 173; uint32_t java_name_index (0xad)
	}, ; 100
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554759, ; uint32_t type_token_id (0x2000147)
		i32 117; uint32_t java_name_index (0x75)
	}, ; 101
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554631, ; uint32_t type_token_id (0x20000c7)
		i32 62; uint32_t java_name_index (0x3e)
	}, ; 102
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554856, ; uint32_t type_token_id (0x20001a8)
		i32 177; uint32_t java_name_index (0xb1)
	}, ; 103
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554757, ; uint32_t type_token_id (0x2000145)
		i32 116; uint32_t java_name_index (0x74)
	}, ; 104
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554772, ; uint32_t type_token_id (0x2000154)
		i32 124; uint32_t java_name_index (0x7c)
	}, ; 105
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554574, ; uint32_t type_token_id (0x200008e)
		i32 26; uint32_t java_name_index (0x1a)
	}, ; 106
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554643, ; uint32_t type_token_id (0x20000d3)
		i32 69; uint32_t java_name_index (0x45)
	}, ; 107
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 123; uint32_t java_name_index (0x7b)
	}, ; 108
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554633, ; uint32_t type_token_id (0x20000c9)
		i32 64; uint32_t java_name_index (0x40)
	}, ; 109
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554773, ; uint32_t type_token_id (0x2000155)
		i32 125; uint32_t java_name_index (0x7d)
	}, ; 110
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554817, ; uint32_t type_token_id (0x2000181)
		i32 150; uint32_t java_name_index (0x96)
	}, ; 111
	%struct.TypeMapJava {
		i32 0, ; uint32_t module_index (0x0)
		i32 33554753, ; uint32_t type_token_id (0x2000141)
		i32 0; uint32_t java_name_index (0x0)
	}, ; 112
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554740, ; uint32_t type_token_id (0x2000134)
		i32 103; uint32_t java_name_index (0x67)
	}, ; 113
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 142; uint32_t java_name_index (0x8e)
	}, ; 114
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554837, ; uint32_t type_token_id (0x2000195)
		i32 164; uint32_t java_name_index (0xa4)
	}, ; 115
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554832, ; uint32_t type_token_id (0x2000190)
		i32 160; uint32_t java_name_index (0xa0)
	}, ; 116
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554816, ; uint32_t type_token_id (0x2000180)
		i32 149; uint32_t java_name_index (0x95)
	}, ; 117
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554634, ; uint32_t type_token_id (0x20000ca)
		i32 65; uint32_t java_name_index (0x41)
	}, ; 118
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554608, ; uint32_t type_token_id (0x20000b0)
		i32 48; uint32_t java_name_index (0x30)
	}, ; 119
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554862, ; uint32_t type_token_id (0x20001ae)
		i32 183; uint32_t java_name_index (0xb7)
	}, ; 120
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554636, ; uint32_t type_token_id (0x20000cc)
		i32 67; uint32_t java_name_index (0x43)
	}, ; 121
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554748, ; uint32_t type_token_id (0x200013c)
		i32 111; uint32_t java_name_index (0x6f)
	}, ; 122
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554891, ; uint32_t type_token_id (0x20001cb)
		i32 206; uint32_t java_name_index (0xce)
	}, ; 123
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554789, ; uint32_t type_token_id (0x2000165)
		i32 136; uint32_t java_name_index (0x88)
	}, ; 124
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554835, ; uint32_t type_token_id (0x2000193)
		i32 162; uint32_t java_name_index (0xa2)
	}, ; 125
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 127; uint32_t java_name_index (0x7f)
	}, ; 126
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554843, ; uint32_t type_token_id (0x200019b)
		i32 168; uint32_t java_name_index (0xa8)
	}, ; 127
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554570, ; uint32_t type_token_id (0x200008a)
		i32 22; uint32_t java_name_index (0x16)
	}, ; 128
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554784, ; uint32_t type_token_id (0x2000160)
		i32 131; uint32_t java_name_index (0x83)
	}, ; 129
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554846, ; uint32_t type_token_id (0x200019e)
		i32 170; uint32_t java_name_index (0xaa)
	}, ; 130
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554892, ; uint32_t type_token_id (0x20001cc)
		i32 207; uint32_t java_name_index (0xcf)
	}, ; 131
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554620, ; uint32_t type_token_id (0x20000bc)
		i32 57; uint32_t java_name_index (0x39)
	}, ; 132
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 10; uint32_t java_name_index (0xa)
	}, ; 133
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554647, ; uint32_t type_token_id (0x20000d7)
		i32 72; uint32_t java_name_index (0x48)
	}, ; 134
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554579, ; uint32_t type_token_id (0x2000093)
		i32 31; uint32_t java_name_index (0x1f)
	}, ; 135
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554755, ; uint32_t type_token_id (0x2000143)
		i32 115; uint32_t java_name_index (0x73)
	}, ; 136
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 20; uint32_t java_name_index (0x14)
	}, ; 137
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554866, ; uint32_t type_token_id (0x20001b2)
		i32 186; uint32_t java_name_index (0xba)
	}, ; 138
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554595, ; uint32_t type_token_id (0x20000a3)
		i32 37; uint32_t java_name_index (0x25)
	}, ; 139
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554601, ; uint32_t type_token_id (0x20000a9)
		i32 42; uint32_t java_name_index (0x2a)
	}, ; 140
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 151; uint32_t java_name_index (0x97)
	}, ; 141
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554578, ; uint32_t type_token_id (0x2000092)
		i32 30; uint32_t java_name_index (0x1e)
	}, ; 142
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554876, ; uint32_t type_token_id (0x20001bc)
		i32 193; uint32_t java_name_index (0xc1)
	}, ; 143
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554786, ; uint32_t type_token_id (0x2000162)
		i32 133; uint32_t java_name_index (0x85)
	}, ; 144
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554885, ; uint32_t type_token_id (0x20001c5)
		i32 201; uint32_t java_name_index (0xc9)
	}, ; 145
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 121; uint32_t java_name_index (0x79)
	}, ; 146
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554645, ; uint32_t type_token_id (0x20000d5)
		i32 71; uint32_t java_name_index (0x47)
	}, ; 147
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 35; uint32_t java_name_index (0x23)
	}, ; 148
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554644, ; uint32_t type_token_id (0x20000d4)
		i32 70; uint32_t java_name_index (0x46)
	}, ; 149
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554865, ; uint32_t type_token_id (0x20001b1)
		i32 185; uint32_t java_name_index (0xb9)
	}, ; 150
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554907, ; uint32_t type_token_id (0x20001db)
		i32 208; uint32_t java_name_index (0xd0)
	}, ; 151
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554853, ; uint32_t type_token_id (0x20001a5)
		i32 175; uint32_t java_name_index (0xaf)
	}, ; 152
	%struct.TypeMapJava {
		i32 0, ; uint32_t module_index (0x0)
		i32 33554755, ; uint32_t type_token_id (0x2000143)
		i32 2; uint32_t java_name_index (0x2)
	}, ; 153
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554606, ; uint32_t type_token_id (0x20000ae)
		i32 47; uint32_t java_name_index (0x2f)
	}, ; 154
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554741, ; uint32_t type_token_id (0x2000135)
		i32 104; uint32_t java_name_index (0x68)
	}, ; 155
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 58; uint32_t java_name_index (0x3a)
	}, ; 156
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554749, ; uint32_t type_token_id (0x200013d)
		i32 112; uint32_t java_name_index (0x70)
	}, ; 157
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 12; uint32_t java_name_index (0xc)
	}, ; 158
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554831, ; uint32_t type_token_id (0x200018f)
		i32 159; uint32_t java_name_index (0x9f)
	}, ; 159
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554734, ; uint32_t type_token_id (0x200012e)
		i32 97; uint32_t java_name_index (0x61)
	}, ; 160
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554548, ; uint32_t type_token_id (0x2000074)
		i32 9; uint32_t java_name_index (0x9)
	}, ; 161
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554879, ; uint32_t type_token_id (0x20001bf)
		i32 196; uint32_t java_name_index (0xc4)
	}, ; 162
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 128; uint32_t java_name_index (0x80)
	}, ; 163
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554839, ; uint32_t type_token_id (0x2000197)
		i32 166; uint32_t java_name_index (0xa6)
	}, ; 164
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554597, ; uint32_t type_token_id (0x20000a5)
		i32 38; uint32_t java_name_index (0x26)
	}, ; 165
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554707, ; uint32_t type_token_id (0x2000113)
		i32 88; uint32_t java_name_index (0x58)
	}, ; 166
	%struct.TypeMapJava {
		i32 0, ; uint32_t module_index (0x0)
		i32 33554757, ; uint32_t type_token_id (0x2000145)
		i32 4; uint32_t java_name_index (0x4)
	}, ; 167
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 0, ; uint32_t type_token_id (0x0)
		i32 146; uint32_t java_name_index (0x92)
	}, ; 168
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554617, ; uint32_t type_token_id (0x20000b9)
		i32 55; uint32_t java_name_index (0x37)
	}, ; 169
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554886, ; uint32_t type_token_id (0x20001c6)
		i32 202; uint32_t java_name_index (0xca)
	}, ; 170
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554829, ; uint32_t type_token_id (0x200018d)
		i32 157; uint32_t java_name_index (0x9d)
	}, ; 171
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554706, ; uint32_t type_token_id (0x2000112)
		i32 87; uint32_t java_name_index (0x57)
	}, ; 172
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554739, ; uint32_t type_token_id (0x2000133)
		i32 102; uint32_t java_name_index (0x66)
	}, ; 173
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554861, ; uint32_t type_token_id (0x20001ad)
		i32 182; uint32_t java_name_index (0xb6)
	}, ; 174
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554602, ; uint32_t type_token_id (0x20000aa)
		i32 43; uint32_t java_name_index (0x2b)
	}, ; 175
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554546, ; uint32_t type_token_id (0x2000072)
		i32 8; uint32_t java_name_index (0x8)
	}, ; 176
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554830, ; uint32_t type_token_id (0x200018e)
		i32 158; uint32_t java_name_index (0x9e)
	}, ; 177
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554728, ; uint32_t type_token_id (0x2000128)
		i32 91; uint32_t java_name_index (0x5b)
	}, ; 178
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554660, ; uint32_t type_token_id (0x20000e4)
		i32 80; uint32_t java_name_index (0x50)
	}, ; 179
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554787, ; uint32_t type_token_id (0x2000163)
		i32 134; uint32_t java_name_index (0x86)
	}, ; 180
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554612, ; uint32_t type_token_id (0x20000b4)
		i32 52; uint32_t java_name_index (0x34)
	}, ; 181
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554733, ; uint32_t type_token_id (0x200012d)
		i32 96; uint32_t java_name_index (0x60)
	}, ; 182
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554859, ; uint32_t type_token_id (0x20001ab)
		i32 180; uint32_t java_name_index (0xb4)
	}, ; 183
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554750, ; uint32_t type_token_id (0x200013e)
		i32 113; uint32_t java_name_index (0x71)
	}, ; 184
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554844, ; uint32_t type_token_id (0x200019c)
		i32 169; uint32_t java_name_index (0xa9)
	}, ; 185
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554807, ; uint32_t type_token_id (0x2000177)
		i32 144; uint32_t java_name_index (0x90)
	}, ; 186
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554610, ; uint32_t type_token_id (0x20000b2)
		i32 50; uint32_t java_name_index (0x32)
	}, ; 187
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554769, ; uint32_t type_token_id (0x2000151)
		i32 122; uint32_t java_name_index (0x7a)
	}, ; 188
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554746, ; uint32_t type_token_id (0x200013a)
		i32 109; uint32_t java_name_index (0x6d)
	}, ; 189
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554580, ; uint32_t type_token_id (0x2000094)
		i32 32; uint32_t java_name_index (0x20)
	}, ; 190
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554691, ; uint32_t type_token_id (0x2000103)
		i32 83; uint32_t java_name_index (0x53)
	}, ; 191
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554562, ; uint32_t type_token_id (0x2000082)
		i32 17; uint32_t java_name_index (0x11)
	}, ; 192
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554594, ; uint32_t type_token_id (0x20000a2)
		i32 36; uint32_t java_name_index (0x24)
	}, ; 193
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554765, ; uint32_t type_token_id (0x200014d)
		i32 120; uint32_t java_name_index (0x78)
	}, ; 194
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554732, ; uint32_t type_token_id (0x200012c)
		i32 95; uint32_t java_name_index (0x5f)
	}, ; 195
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554864, ; uint32_t type_token_id (0x20001b0)
		i32 184; uint32_t java_name_index (0xb8)
	}, ; 196
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554635, ; uint32_t type_token_id (0x20000cb)
		i32 66; uint32_t java_name_index (0x42)
	}, ; 197
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554763, ; uint32_t type_token_id (0x200014b)
		i32 119; uint32_t java_name_index (0x77)
	}, ; 198
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554648, ; uint32_t type_token_id (0x20000d8)
		i32 73; uint32_t java_name_index (0x49)
	}, ; 199
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554625, ; uint32_t type_token_id (0x20000c1)
		i32 60; uint32_t java_name_index (0x3c)
	}, ; 200
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554652, ; uint32_t type_token_id (0x20000dc)
		i32 76; uint32_t java_name_index (0x4c)
	}, ; 201
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554854, ; uint32_t type_token_id (0x20001a6)
		i32 176; uint32_t java_name_index (0xb0)
	}, ; 202
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554605, ; uint32_t type_token_id (0x20000ad)
		i32 46; uint32_t java_name_index (0x2e)
	}, ; 203
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554564, ; uint32_t type_token_id (0x2000084)
		i32 18; uint32_t java_name_index (0x12)
	}, ; 204
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554847, ; uint32_t type_token_id (0x200019f)
		i32 171; uint32_t java_name_index (0xab)
	}, ; 205
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554708, ; uint32_t type_token_id (0x2000114)
		i32 89; uint32_t java_name_index (0x59)
	}, ; 206
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554742, ; uint32_t type_token_id (0x2000136)
		i32 105; uint32_t java_name_index (0x69)
	}, ; 207
	%struct.TypeMapJava {
		i32 1, ; uint32_t module_index (0x1)
		i32 33554615, ; uint32_t type_token_id (0x20000b7)
		i32 53; uint32_t java_name_index (0x35)
	} ; 208
], align 4

; Java type names
@java_type_names = dso_local local_unnamed_addr constant [209 x ptr] [
	ptr @.str.0, ; 0
	ptr @.str.1, ; 1
	ptr @.str.2, ; 2
	ptr @.str.3, ; 3
	ptr @.str.4, ; 4
	ptr @.str.5, ; 5
	ptr @.str.6, ; 6
	ptr @.str.7, ; 7
	ptr @.str.8, ; 8
	ptr @.str.9, ; 9
	ptr @.str.10, ; 10
	ptr @.str.11, ; 11
	ptr @.str.12, ; 12
	ptr @.str.13, ; 13
	ptr @.str.14, ; 14
	ptr @.str.15, ; 15
	ptr @.str.16, ; 16
	ptr @.str.17, ; 17
	ptr @.str.18, ; 18
	ptr @.str.19, ; 19
	ptr @.str.20, ; 20
	ptr @.str.21, ; 21
	ptr @.str.22, ; 22
	ptr @.str.23, ; 23
	ptr @.str.24, ; 24
	ptr @.str.25, ; 25
	ptr @.str.26, ; 26
	ptr @.str.27, ; 27
	ptr @.str.28, ; 28
	ptr @.str.29, ; 29
	ptr @.str.30, ; 30
	ptr @.str.31, ; 31
	ptr @.str.32, ; 32
	ptr @.str.33, ; 33
	ptr @.str.34, ; 34
	ptr @.str.35, ; 35
	ptr @.str.36, ; 36
	ptr @.str.37, ; 37
	ptr @.str.38, ; 38
	ptr @.str.39, ; 39
	ptr @.str.40, ; 40
	ptr @.str.41, ; 41
	ptr @.str.42, ; 42
	ptr @.str.43, ; 43
	ptr @.str.44, ; 44
	ptr @.str.45, ; 45
	ptr @.str.46, ; 46
	ptr @.str.47, ; 47
	ptr @.str.48, ; 48
	ptr @.str.49, ; 49
	ptr @.str.50, ; 50
	ptr @.str.51, ; 51
	ptr @.str.52, ; 52
	ptr @.str.53, ; 53
	ptr @.str.54, ; 54
	ptr @.str.55, ; 55
	ptr @.str.56, ; 56
	ptr @.str.57, ; 57
	ptr @.str.58, ; 58
	ptr @.str.59, ; 59
	ptr @.str.60, ; 60
	ptr @.str.61, ; 61
	ptr @.str.62, ; 62
	ptr @.str.63, ; 63
	ptr @.str.64, ; 64
	ptr @.str.65, ; 65
	ptr @.str.66, ; 66
	ptr @.str.67, ; 67
	ptr @.str.68, ; 68
	ptr @.str.69, ; 69
	ptr @.str.70, ; 70
	ptr @.str.71, ; 71
	ptr @.str.72, ; 72
	ptr @.str.73, ; 73
	ptr @.str.74, ; 74
	ptr @.str.75, ; 75
	ptr @.str.76, ; 76
	ptr @.str.77, ; 77
	ptr @.str.78, ; 78
	ptr @.str.79, ; 79
	ptr @.str.80, ; 80
	ptr @.str.81, ; 81
	ptr @.str.82, ; 82
	ptr @.str.83, ; 83
	ptr @.str.84, ; 84
	ptr @.str.85, ; 85
	ptr @.str.86, ; 86
	ptr @.str.87, ; 87
	ptr @.str.88, ; 88
	ptr @.str.89, ; 89
	ptr @.str.90, ; 90
	ptr @.str.91, ; 91
	ptr @.str.92, ; 92
	ptr @.str.93, ; 93
	ptr @.str.94, ; 94
	ptr @.str.95, ; 95
	ptr @.str.96, ; 96
	ptr @.str.97, ; 97
	ptr @.str.98, ; 98
	ptr @.str.99, ; 99
	ptr @.str.100, ; 100
	ptr @.str.101, ; 101
	ptr @.str.102, ; 102
	ptr @.str.103, ; 103
	ptr @.str.104, ; 104
	ptr @.str.105, ; 105
	ptr @.str.106, ; 106
	ptr @.str.107, ; 107
	ptr @.str.108, ; 108
	ptr @.str.109, ; 109
	ptr @.str.110, ; 110
	ptr @.str.111, ; 111
	ptr @.str.112, ; 112
	ptr @.str.113, ; 113
	ptr @.str.114, ; 114
	ptr @.str.115, ; 115
	ptr @.str.116, ; 116
	ptr @.str.117, ; 117
	ptr @.str.118, ; 118
	ptr @.str.119, ; 119
	ptr @.str.120, ; 120
	ptr @.str.121, ; 121
	ptr @.str.122, ; 122
	ptr @.str.123, ; 123
	ptr @.str.124, ; 124
	ptr @.str.125, ; 125
	ptr @.str.126, ; 126
	ptr @.str.127, ; 127
	ptr @.str.128, ; 128
	ptr @.str.129, ; 129
	ptr @.str.130, ; 130
	ptr @.str.131, ; 131
	ptr @.str.132, ; 132
	ptr @.str.133, ; 133
	ptr @.str.134, ; 134
	ptr @.str.135, ; 135
	ptr @.str.136, ; 136
	ptr @.str.137, ; 137
	ptr @.str.138, ; 138
	ptr @.str.139, ; 139
	ptr @.str.140, ; 140
	ptr @.str.141, ; 141
	ptr @.str.142, ; 142
	ptr @.str.143, ; 143
	ptr @.str.144, ; 144
	ptr @.str.145, ; 145
	ptr @.str.146, ; 146
	ptr @.str.147, ; 147
	ptr @.str.148, ; 148
	ptr @.str.149, ; 149
	ptr @.str.150, ; 150
	ptr @.str.151, ; 151
	ptr @.str.152, ; 152
	ptr @.str.153, ; 153
	ptr @.str.154, ; 154
	ptr @.str.155, ; 155
	ptr @.str.156, ; 156
	ptr @.str.157, ; 157
	ptr @.str.158, ; 158
	ptr @.str.159, ; 159
	ptr @.str.160, ; 160
	ptr @.str.161, ; 161
	ptr @.str.162, ; 162
	ptr @.str.163, ; 163
	ptr @.str.164, ; 164
	ptr @.str.165, ; 165
	ptr @.str.166, ; 166
	ptr @.str.167, ; 167
	ptr @.str.168, ; 168
	ptr @.str.169, ; 169
	ptr @.str.170, ; 170
	ptr @.str.171, ; 171
	ptr @.str.172, ; 172
	ptr @.str.173, ; 173
	ptr @.str.174, ; 174
	ptr @.str.175, ; 175
	ptr @.str.176, ; 176
	ptr @.str.177, ; 177
	ptr @.str.178, ; 178
	ptr @.str.179, ; 179
	ptr @.str.180, ; 180
	ptr @.str.181, ; 181
	ptr @.str.182, ; 182
	ptr @.str.183, ; 183
	ptr @.str.184, ; 184
	ptr @.str.185, ; 185
	ptr @.str.186, ; 186
	ptr @.str.187, ; 187
	ptr @.str.188, ; 188
	ptr @.str.189, ; 189
	ptr @.str.190, ; 190
	ptr @.str.191, ; 191
	ptr @.str.192, ; 192
	ptr @.str.193, ; 193
	ptr @.str.194, ; 194
	ptr @.str.195, ; 195
	ptr @.str.196, ; 196
	ptr @.str.197, ; 197
	ptr @.str.198, ; 198
	ptr @.str.199, ; 199
	ptr @.str.200, ; 200
	ptr @.str.201, ; 201
	ptr @.str.202, ; 202
	ptr @.str.203, ; 203
	ptr @.str.204, ; 204
	ptr @.str.205, ; 205
	ptr @.str.206, ; 206
	ptr @.str.207, ; 207
	ptr @.str.208 ; 208
], align 4

; Strings
@.str.0 = private unnamed_addr constant [43 x i8] c"crc643ed84fd1f1dfedcf/ApkUpdateOverlayView\00", align 1
@.str.1 = private unnamed_addr constant [38 x i8] c"crc643ed84fd1f1dfedcf/LicenseGateView\00", align 1
@.str.2 = private unnamed_addr constant [35 x i8] c"crc643ed84fd1f1dfedcf/MainActivity\00", align 1
@.str.3 = private unnamed_addr constant [47 x i8] c"crc643ed84fd1f1dfedcf/ApkInstallResultReceiver\00", align 1
@.str.4 = private unnamed_addr constant [45 x i8] c"crc643ed84fd1f1dfedcf/VilaYacantoAndroidView\00", align 1
@.str.5 = private unnamed_addr constant [32 x i8] c"javax/security/cert/Certificate\00", align 1
@.str.6 = private unnamed_addr constant [36 x i8] c"javax/security/cert/X509Certificate\00", align 1
@.str.7 = private unnamed_addr constant [28 x i8] c"javax/security/auth/Subject\00", align 1
@.str.8 = private unnamed_addr constant [24 x i8] c"javax/net/SocketFactory\00", align 1
@.str.9 = private unnamed_addr constant [33 x i8] c"javax/net/ssl/HttpsURLConnection\00", align 1
@.str.10 = private unnamed_addr constant [31 x i8] c"javax/net/ssl/HostnameVerifier\00", align 1
@.str.11 = private unnamed_addr constant [25 x i8] c"javax/net/ssl/KeyManager\00", align 1
@.str.12 = private unnamed_addr constant [25 x i8] c"javax/net/ssl/SSLSession\00", align 1
@.str.13 = private unnamed_addr constant [32 x i8] c"javax/net/ssl/SSLSessionContext\00", align 1
@.str.14 = private unnamed_addr constant [27 x i8] c"javax/net/ssl/TrustManager\00", align 1
@.str.15 = private unnamed_addr constant [32 x i8] c"javax/net/ssl/KeyManagerFactory\00", align 1
@.str.16 = private unnamed_addr constant [25 x i8] c"javax/net/ssl/SSLContext\00", align 1
@.str.17 = private unnamed_addr constant [31 x i8] c"javax/net/ssl/SSLSocketFactory\00", align 1
@.str.18 = private unnamed_addr constant [34 x i8] c"javax/net/ssl/TrustManagerFactory\00", align 1
@.str.19 = private unnamed_addr constant [20 x i8] c"javax/crypto/Cipher\00", align 1
@.str.20 = private unnamed_addr constant [23 x i8] c"javax/crypto/SecretKey\00", align 1
@.str.21 = private unnamed_addr constant [26 x i8] c"javax/crypto/KeyGenerator\00", align 1
@.str.22 = private unnamed_addr constant [35 x i8] c"javax/crypto/spec/GCMParameterSpec\00", align 1
@.str.23 = private unnamed_addr constant [22 x i8] c"android/widget/Button\00", align 1
@.str.24 = private unnamed_addr constant [24 x i8] c"android/widget/EditText\00", align 1
@.str.25 = private unnamed_addr constant [27 x i8] c"android/widget/FrameLayout\00", align 1
@.str.26 = private unnamed_addr constant [40 x i8] c"android/widget/FrameLayout$LayoutParams\00", align 1
@.str.27 = private unnamed_addr constant [28 x i8] c"android/widget/LinearLayout\00", align 1
@.str.28 = private unnamed_addr constant [41 x i8] c"android/widget/LinearLayout$LayoutParams\00", align 1
@.str.29 = private unnamed_addr constant [27 x i8] c"android/widget/ProgressBar\00", align 1
@.str.30 = private unnamed_addr constant [26 x i8] c"android/widget/ScrollView\00", align 1
@.str.31 = private unnamed_addr constant [24 x i8] c"android/widget/TextView\00", align 1
@.str.32 = private unnamed_addr constant [21 x i8] c"android/widget/Toast\00", align 1
@.str.33 = private unnamed_addr constant [25 x i8] c"android/widget/VideoView\00", align 1
@.str.34 = private unnamed_addr constant [28 x i8] c"android/util/DisplayMetrics\00", align 1
@.str.35 = private unnamed_addr constant [26 x i8] c"android/util/AttributeSet\00", align 1
@.str.36 = private unnamed_addr constant [46 x i8] c"android/security/keystore/KeyGenParameterSpec\00", align 1
@.str.37 = private unnamed_addr constant [54 x i8] c"android/security/keystore/KeyGenParameterSpec$Builder\00", align 1
@.str.38 = private unnamed_addr constant [26 x i8] c"android/provider/Settings\00", align 1
@.str.39 = private unnamed_addr constant [41 x i8] c"android/provider/Settings$NameValueTable\00", align 1
@.str.40 = private unnamed_addr constant [33 x i8] c"android/provider/Settings$Secure\00", align 1
@.str.41 = private unnamed_addr constant [22 x i8] c"android/os/BaseBundle\00", align 1
@.str.42 = private unnamed_addr constant [17 x i8] c"android/os/Build\00", align 1
@.str.43 = private unnamed_addr constant [25 x i8] c"android/os/Build$VERSION\00", align 1
@.str.44 = private unnamed_addr constant [18 x i8] c"android/os/Bundle\00", align 1
@.str.45 = private unnamed_addr constant [19 x i8] c"android/os/Handler\00", align 1
@.str.46 = private unnamed_addr constant [18 x i8] c"android/os/Looper\00", align 1
@.str.47 = private unnamed_addr constant [18 x i8] c"android/os/StatFs\00", align 1
@.str.48 = private unnamed_addr constant [32 x i8] c"android/net/ConnectivityManager\00", align 1
@.str.49 = private unnamed_addr constant [20 x i8] c"android/net/Network\00", align 1
@.str.50 = private unnamed_addr constant [32 x i8] c"android/net/NetworkCapabilities\00", align 1
@.str.51 = private unnamed_addr constant [24 x i8] c"android/net/NetworkInfo\00", align 1
@.str.52 = private unnamed_addr constant [16 x i8] c"android/net/Uri\00", align 1
@.str.53 = private unnamed_addr constant [30 x i8] c"android/media/AudioAttributes\00", align 1
@.str.54 = private unnamed_addr constant [38 x i8] c"android/media/AudioAttributes$Builder\00", align 1
@.str.55 = private unnamed_addr constant [26 x i8] c"android/media/MediaPlayer\00", align 1
@.str.56 = private unnamed_addr constant [47 x i8] c"android/media/MediaPlayer$OnCompletionListener\00", align 1
@.str.57 = private unnamed_addr constant [63 x i8] c"mono/android/media/MediaPlayer_OnCompletionListenerImplementor\00", align 1
@.str.58 = private unnamed_addr constant [42 x i8] c"android/media/MediaPlayer$OnErrorListener\00", align 1
@.str.59 = private unnamed_addr constant [58 x i8] c"mono/android/media/MediaPlayer_OnErrorListenerImplementor\00", align 1
@.str.60 = private unnamed_addr constant [24 x i8] c"android/media/SoundPool\00", align 1
@.str.61 = private unnamed_addr constant [32 x i8] c"android/media/SoundPool$Builder\00", align 1
@.str.62 = private unnamed_addr constant [21 x i8] c"android/app/Activity\00", align 1
@.str.63 = private unnamed_addr constant [24 x i8] c"android/app/AlertDialog\00", align 1
@.str.64 = private unnamed_addr constant [32 x i8] c"android/app/AlertDialog$Builder\00", align 1
@.str.65 = private unnamed_addr constant [24 x i8] c"android/app/Application\00", align 1
@.str.66 = private unnamed_addr constant [19 x i8] c"android/app/Dialog\00", align 1
@.str.67 = private unnamed_addr constant [26 x i8] c"android/app/PendingIntent\00", align 1
@.str.68 = private unnamed_addr constant [40 x i8] c"android/view/WindowManager$LayoutParams\00", align 1
@.str.69 = private unnamed_addr constant [33 x i8] c"android/view/ContextThemeWrapper\00", align 1
@.str.70 = private unnamed_addr constant [27 x i8] c"android/view/DisplayCutout\00", align 1
@.str.71 = private unnamed_addr constant [24 x i8] c"android/view/InputEvent\00", align 1
@.str.72 = private unnamed_addr constant [25 x i8] c"android/view/MotionEvent\00", align 1
@.str.73 = private unnamed_addr constant [25 x i8] c"android/view/SurfaceView\00", align 1
@.str.74 = private unnamed_addr constant [18 x i8] c"android/view/View\00", align 1
@.str.75 = private unnamed_addr constant [34 x i8] c"android/view/View$OnClickListener\00", align 1
@.str.76 = private unnamed_addr constant [50 x i8] c"mono/android/view/View_OnClickListenerImplementor\00", align 1
@.str.77 = private unnamed_addr constant [23 x i8] c"android/view/ViewGroup\00", align 1
@.str.78 = private unnamed_addr constant [36 x i8] c"android/view/ViewGroup$LayoutParams\00", align 1
@.str.79 = private unnamed_addr constant [42 x i8] c"android/view/ViewGroup$MarginLayoutParams\00", align 1
@.str.80 = private unnamed_addr constant [20 x i8] c"android/view/Window\00", align 1
@.str.81 = private unnamed_addr constant [26 x i8] c"android/view/WindowInsets\00", align 1
@.str.82 = private unnamed_addr constant [31 x i8] c"android/view/WindowInsets$Type\00", align 1
@.str.83 = private unnamed_addr constant [40 x i8] c"mono/android/runtime/InputStreamAdapter\00", align 1
@.str.84 = private unnamed_addr constant [21 x i8] c"java/util/Collection\00", align 1
@.str.85 = private unnamed_addr constant [18 x i8] c"java/util/HashMap\00", align 1
@.str.86 = private unnamed_addr constant [20 x i8] c"java/util/ArrayList\00", align 1
@.str.87 = private unnamed_addr constant [32 x i8] c"mono/android/runtime/JavaObject\00", align 1
@.str.88 = private unnamed_addr constant [35 x i8] c"android/runtime/JavaProxyThrowable\00", align 1
@.str.89 = private unnamed_addr constant [18 x i8] c"java/util/HashSet\00", align 1
@.str.90 = private unnamed_addr constant [41 x i8] c"mono/android/runtime/OutputStreamAdapter\00", align 1
@.str.91 = private unnamed_addr constant [24 x i8] c"android/graphics/Bitmap\00", align 1
@.str.92 = private unnamed_addr constant [31 x i8] c"android/graphics/Bitmap$Config\00", align 1
@.str.93 = private unnamed_addr constant [31 x i8] c"android/graphics/BitmapFactory\00", align 1
@.str.94 = private unnamed_addr constant [39 x i8] c"android/graphics/BitmapFactory$Options\00", align 1
@.str.95 = private unnamed_addr constant [24 x i8] c"android/graphics/Canvas\00", align 1
@.str.96 = private unnamed_addr constant [29 x i8] c"android/graphics/ColorFilter\00", align 1
@.str.97 = private unnamed_addr constant [24 x i8] c"android/graphics/Insets\00", align 1
@.str.98 = private unnamed_addr constant [32 x i8] c"android/graphics/LinearGradient\00", align 1
@.str.99 = private unnamed_addr constant [24 x i8] c"android/graphics/Matrix\00", align 1
@.str.100 = private unnamed_addr constant [23 x i8] c"android/graphics/Paint\00", align 1
@.str.101 = private unnamed_addr constant [29 x i8] c"android/graphics/Paint$Align\00", align 1
@.str.102 = private unnamed_addr constant [29 x i8] c"android/graphics/Paint$Style\00", align 1
@.str.103 = private unnamed_addr constant [22 x i8] c"android/graphics/Path\00", align 1
@.str.104 = private unnamed_addr constant [32 x i8] c"android/graphics/Path$Direction\00", align 1
@.str.105 = private unnamed_addr constant [28 x i8] c"android/graphics/PorterDuff\00", align 1
@.str.106 = private unnamed_addr constant [33 x i8] c"android/graphics/PorterDuff$Mode\00", align 1
@.str.107 = private unnamed_addr constant [36 x i8] c"android/graphics/PorterDuffXfermode\00", align 1
@.str.108 = private unnamed_addr constant [32 x i8] c"android/graphics/RadialGradient\00", align 1
@.str.109 = private unnamed_addr constant [22 x i8] c"android/graphics/Rect\00", align 1
@.str.110 = private unnamed_addr constant [23 x i8] c"android/graphics/RectF\00", align 1
@.str.111 = private unnamed_addr constant [24 x i8] c"android/graphics/Shader\00", align 1
@.str.112 = private unnamed_addr constant [33 x i8] c"android/graphics/Shader$TileMode\00", align 1
@.str.113 = private unnamed_addr constant [26 x i8] c"android/graphics/Typeface\00", align 1
@.str.114 = private unnamed_addr constant [26 x i8] c"android/graphics/Xfermode\00", align 1
@.str.115 = private unnamed_addr constant [35 x i8] c"android/graphics/drawable/Drawable\00", align 1
@.str.116 = private unnamed_addr constant [43 x i8] c"android/graphics/drawable/GradientDrawable\00", align 1
@.str.117 = private unnamed_addr constant [34 x i8] c"android/content/BroadcastReceiver\00", align 1
@.str.118 = private unnamed_addr constant [32 x i8] c"android/content/ContentResolver\00", align 1
@.str.119 = private unnamed_addr constant [24 x i8] c"android/content/Context\00", align 1
@.str.120 = private unnamed_addr constant [31 x i8] c"android/content/ContextWrapper\00", align 1
@.str.121 = private unnamed_addr constant [48 x i8] c"android/content/DialogInterface$OnClickListener\00", align 1
@.str.122 = private unnamed_addr constant [64 x i8] c"mono/android/content/DialogInterface_OnClickListenerImplementor\00", align 1
@.str.123 = private unnamed_addr constant [32 x i8] c"android/content/DialogInterface\00", align 1
@.str.124 = private unnamed_addr constant [23 x i8] c"android/content/Intent\00", align 1
@.str.125 = private unnamed_addr constant [29 x i8] c"android/content/IntentSender\00", align 1
@.str.126 = private unnamed_addr constant [41 x i8] c"android/content/SharedPreferences$Editor\00", align 1
@.str.127 = private unnamed_addr constant [67 x i8] c"android/content/SharedPreferences$OnSharedPreferenceChangeListener\00", align 1
@.str.128 = private unnamed_addr constant [34 x i8] c"android/content/SharedPreferences\00", align 1
@.str.129 = private unnamed_addr constant [33 x i8] c"android/content/res/AssetManager\00", align 1
@.str.130 = private unnamed_addr constant [30 x i8] c"android/content/res/Resources\00", align 1
@.str.131 = private unnamed_addr constant [34 x i8] c"android/content/pm/PackageManager\00", align 1
@.str.132 = private unnamed_addr constant [35 x i8] c"android/content/pm/ApplicationInfo\00", align 1
@.str.133 = private unnamed_addr constant [31 x i8] c"android/content/pm/PackageInfo\00", align 1
@.str.134 = private unnamed_addr constant [36 x i8] c"android/content/pm/PackageInstaller\00", align 1
@.str.135 = private unnamed_addr constant [44 x i8] c"android/content/pm/PackageInstaller$Session\00", align 1
@.str.136 = private unnamed_addr constant [50 x i8] c"android/content/pm/PackageInstaller$SessionParams\00", align 1
@.str.137 = private unnamed_addr constant [35 x i8] c"android/content/pm/PackageItemInfo\00", align 1
@.str.138 = private unnamed_addr constant [22 x i8] c"java/util/Enumeration\00", align 1
@.str.139 = private unnamed_addr constant [19 x i8] c"java/util/Iterator\00", align 1
@.str.140 = private unnamed_addr constant [17 x i8] c"java/util/Random\00", align 1
@.str.141 = private unnamed_addr constant [28 x i8] c"java/util/function/Consumer\00", align 1
@.str.142 = private unnamed_addr constant [18 x i8] c"java/security/Key\00", align 1
@.str.143 = private unnamed_addr constant [24 x i8] c"java/security/Principal\00", align 1
@.str.144 = private unnamed_addr constant [23 x i8] c"java/security/KeyStore\00", align 1
@.str.145 = private unnamed_addr constant [39 x i8] c"java/security/KeyStore$Entry$Attribute\00", align 1
@.str.146 = private unnamed_addr constant [29 x i8] c"java/security/KeyStore$Entry\00", align 1
@.str.147 = private unnamed_addr constant [42 x i8] c"java/security/KeyStore$LoadStoreParameter\00", align 1
@.str.148 = private unnamed_addr constant [43 x i8] c"java/security/KeyStore$ProtectionParameter\00", align 1
@.str.149 = private unnamed_addr constant [38 x i8] c"java/security/KeyStore$SecretKeyEntry\00", align 1
@.str.150 = private unnamed_addr constant [27 x i8] c"java/security/SecureRandom\00", align 1
@.str.151 = private unnamed_addr constant [42 x i8] c"java/security/spec/AlgorithmParameterSpec\00", align 1
@.str.152 = private unnamed_addr constant [31 x i8] c"java/security/cert/Certificate\00", align 1
@.str.153 = private unnamed_addr constant [30 x i8] c"java/nio/channels/FileChannel\00", align 1
@.str.154 = private unnamed_addr constant [51 x i8] c"java/nio/channels/spi/AbstractInterruptibleChannel\00", align 1
@.str.155 = private unnamed_addr constant [26 x i8] c"java/net/ConnectException\00", align 1
@.str.156 = private unnamed_addr constant [27 x i8] c"java/net/HttpURLConnection\00", align 1
@.str.157 = private unnamed_addr constant [27 x i8] c"java/net/InetSocketAddress\00", align 1
@.str.158 = private unnamed_addr constant [27 x i8] c"java/net/ProtocolException\00", align 1
@.str.159 = private unnamed_addr constant [15 x i8] c"java/net/Proxy\00", align 1
@.str.160 = private unnamed_addr constant [20 x i8] c"java/net/Proxy$Type\00", align 1
@.str.161 = private unnamed_addr constant [23 x i8] c"java/net/SocketAddress\00", align 1
@.str.162 = private unnamed_addr constant [25 x i8] c"java/net/SocketException\00", align 1
@.str.163 = private unnamed_addr constant [32 x i8] c"java/net/SocketTimeoutException\00", align 1
@.str.164 = private unnamed_addr constant [33 x i8] c"java/net/UnknownServiceException\00", align 1
@.str.165 = private unnamed_addr constant [13 x i8] c"java/net/URL\00", align 1
@.str.166 = private unnamed_addr constant [23 x i8] c"java/net/URLConnection\00", align 1
@.str.167 = private unnamed_addr constant [13 x i8] c"java/io/File\00", align 1
@.str.168 = private unnamed_addr constant [24 x i8] c"java/io/FileInputStream\00", align 1
@.str.169 = private unnamed_addr constant [20 x i8] c"java/io/InputStream\00", align 1
@.str.170 = private unnamed_addr constant [31 x i8] c"java/io/InterruptedIOException\00", align 1
@.str.171 = private unnamed_addr constant [20 x i8] c"java/io/IOException\00", align 1
@.str.172 = private unnamed_addr constant [21 x i8] c"java/io/Serializable\00", align 1
@.str.173 = private unnamed_addr constant [21 x i8] c"java/io/OutputStream\00", align 1
@.str.174 = private unnamed_addr constant [20 x i8] c"java/io/PrintWriter\00", align 1
@.str.175 = private unnamed_addr constant [21 x i8] c"java/io/StringWriter\00", align 1
@.str.176 = private unnamed_addr constant [15 x i8] c"java/io/Writer\00", align 1
@.str.177 = private unnamed_addr constant [18 x i8] c"java/lang/Boolean\00", align 1
@.str.178 = private unnamed_addr constant [15 x i8] c"java/lang/Byte\00", align 1
@.str.179 = private unnamed_addr constant [20 x i8] c"java/lang/Character\00", align 1
@.str.180 = private unnamed_addr constant [16 x i8] c"java/lang/Class\00", align 1
@.str.181 = private unnamed_addr constant [29 x i8] c"java/lang/ClassCastException\00", align 1
@.str.182 = private unnamed_addr constant [17 x i8] c"java/lang/Double\00", align 1
@.str.183 = private unnamed_addr constant [15 x i8] c"java/lang/Enum\00", align 1
@.str.184 = private unnamed_addr constant [16 x i8] c"java/lang/Error\00", align 1
@.str.185 = private unnamed_addr constant [20 x i8] c"java/lang/Exception\00", align 1
@.str.186 = private unnamed_addr constant [16 x i8] c"java/lang/Float\00", align 1
@.str.187 = private unnamed_addr constant [23 x i8] c"java/lang/CharSequence\00", align 1
@.str.188 = private unnamed_addr constant [35 x i8] c"java/lang/IllegalArgumentException\00", align 1
@.str.189 = private unnamed_addr constant [32 x i8] c"java/lang/IllegalStateException\00", align 1
@.str.190 = private unnamed_addr constant [36 x i8] c"java/lang/IndexOutOfBoundsException\00", align 1
@.str.191 = private unnamed_addr constant [18 x i8] c"java/lang/Integer\00", align 1
@.str.192 = private unnamed_addr constant [19 x i8] c"java/lang/Runnable\00", align 1
@.str.193 = private unnamed_addr constant [17 x i8] c"java/lang/System\00", align 1
@.str.194 = private unnamed_addr constant [15 x i8] c"java/lang/Long\00", align 1
@.str.195 = private unnamed_addr constant [31 x i8] c"java/lang/NullPointerException\00", align 1
@.str.196 = private unnamed_addr constant [17 x i8] c"java/lang/Number\00", align 1
@.str.197 = private unnamed_addr constant [17 x i8] c"java/lang/Object\00", align 1
@.str.198 = private unnamed_addr constant [27 x i8] c"java/lang/RuntimeException\00", align 1
@.str.199 = private unnamed_addr constant [28 x i8] c"java/lang/SecurityException\00", align 1
@.str.200 = private unnamed_addr constant [16 x i8] c"java/lang/Short\00", align 1
@.str.201 = private unnamed_addr constant [28 x i8] c"java/lang/StackTraceElement\00", align 1
@.str.202 = private unnamed_addr constant [17 x i8] c"java/lang/String\00", align 1
@.str.203 = private unnamed_addr constant [17 x i8] c"java/lang/Thread\00", align 1
@.str.204 = private unnamed_addr constant [35 x i8] c"mono/java/lang/RunnableImplementor\00", align 1
@.str.205 = private unnamed_addr constant [20 x i8] c"java/lang/Throwable\00", align 1
@.str.206 = private unnamed_addr constant [40 x i8] c"java/lang/UnsupportedOperationException\00", align 1
@.str.207 = private unnamed_addr constant [24 x i8] c"mono/java/lang/Runnable\00", align 1
@.str.208 = private unnamed_addr constant [25 x i8] c"mono/android/TypeManager\00", align 1

;TypeMapModule
@.TypeMapModule.0_assembly_name = private unnamed_addr constant [20 x i8] c"VilaYacanto.Android\00", align 1
@.TypeMapModule.1_assembly_name = private unnamed_addr constant [13 x i8] c"Mono.Android\00", align 1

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
