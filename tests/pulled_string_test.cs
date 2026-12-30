using System.Numerics;
using slimy_scylla;
using Xunit;

namespace test;

public class pulled_string_test
{
    [Theory, MemberData(nameof(testData))]
    public void test_pulled_string(PulledStringData data)
    {
        var pulled_string = new slimy_scylla_position_smoothing_pulled_string();
        var pulled_string_result = pulled_string.pulled_string(data.position, data.string_length_lines, data.delta);

        // if position or string_length_lines is NaN or infinity it's expected that the output will end up as NaN or infinity
        if (!float.IsNaN(data.position.X) && !float.IsNaN(data.position.Y) &&
            !float.IsNaN(data.string_length_lines.X) && !float.IsNaN(data.string_length_lines.Y))
        {
            Assert.True(!float.IsNaN(pulled_string_result.X) && !float.IsNaN(pulled_string_result.Y),
                $"NaN check failed. Data: <position: {data.position}, string_length_lines: {data.string_length_lines}, delta: {data.delta}> \nGot: {pulled_string_result}");
        }
        if (float.IsFinite(data.position.X) && float.IsFinite(data.position.Y) &&
            float.IsFinite(data.string_length_lines.X) && float.IsFinite(data.string_length_lines.Y))
        {
            Assert.True(float.IsFinite(pulled_string_result.X) && float.IsFinite(pulled_string_result.Y),
                $"Finite check failed. Data: <position: {data.position}, string_length_lines: {data.string_length_lines}, delta: {data.delta}> \nGot: {pulled_string_result}");
        }
        if (data.result != null)
        {
            Assert.True(pulled_string_result == data.result,
                $"Data: <position: {data.position}, string_length_lines: {data.string_length_lines}, delta: {data.delta}> \nExpected: <{data.result.Value.X}f, {data.result.Value.Y}f>, Actual: <{pulled_string_result.X}f, {pulled_string_result.Y}f>");
        }
    }

    public static TheoryData<PulledStringData> testData =
    [
        new PulledStringData(Vector2.One, Vector2.One, Vector2.One, new Vector2(0.29289323f, 0.29289323f)),

        // All permutations of NaN and Zero
        // NaN is not equal to NaN so we cant check the result when NaN is expected
        new PulledStringData(Vector2.NaN, Vector2.NaN, Vector2.NaN, null),
        new PulledStringData(Vector2.NaN, Vector2.NaN, Vector2.Zero, null),
        new PulledStringData(Vector2.NaN, Vector2.Zero, Vector2.Zero, null),
        new PulledStringData(Vector2.Zero, Vector2.NaN, Vector2.Zero, null),
        new PulledStringData(Vector2.Zero, Vector2.Zero, Vector2.NaN, Vector2.Zero),
        new PulledStringData(Vector2.Zero, Vector2.NaN, Vector2.NaN, Vector2.Zero),
        new PulledStringData(Vector2.NaN, Vector2.Zero, Vector2.NaN, null),
        new PulledStringData(Vector2.Zero, Vector2.Zero, Vector2.Zero, Vector2.Zero),

        new PulledStringData(Vector2.NegativeInfinity, Vector2.NegativeInfinity, Vector2.NegativeInfinity, Vector2.NegativeInfinity),
        new PulledStringData(Vector2.PositiveInfinity, Vector2.PositiveInfinity, Vector2.PositiveInfinity, Vector2.PositiveInfinity),
        new PulledStringData(Vector2.One, Vector2.PositiveInfinity, Vector2.One, new Vector2(1, float.NegativeInfinity)),
        new PulledStringData(Vector2.PositiveInfinity, Vector2.One, Vector2.One, Vector2.PositiveInfinity),
        new PulledStringData(Vector2.One, Vector2.One, Vector2.PositiveInfinity, new Vector2(1, 1)),

        // All permutations of UnitX and One
        new PulledStringData(Vector2.UnitX, Vector2.UnitX, Vector2.UnitX, Vector2.UnitX),
        new PulledStringData(Vector2.UnitX, Vector2.UnitX, Vector2.One, Vector2.UnitX),
        new PulledStringData(Vector2.UnitX, Vector2.One, Vector2.One, new Vector2(0.29289323f, -0.70710677f)),
        new PulledStringData(Vector2.One, Vector2.UnitX, Vector2.One, Vector2.One),
        new PulledStringData(Vector2.One, Vector2.One, Vector2.UnitX, Vector2.UnitY),
        new PulledStringData(Vector2.One, Vector2.UnitX, Vector2.UnitX, Vector2.One),
        new PulledStringData(Vector2.UnitX, Vector2.One, Vector2.UnitX, Vector2.Zero),
        // All permutations of UnitY and One
        new PulledStringData(Vector2.UnitY, Vector2.UnitY, Vector2.UnitY, Vector2.Zero),
        new PulledStringData(Vector2.UnitY, Vector2.UnitY, Vector2.One, Vector2.Zero),
        new PulledStringData(Vector2.UnitY, Vector2.One, Vector2.One, new Vector2(-0.70710677f, 0.29289323f)),
        new PulledStringData(Vector2.One, Vector2.UnitY, Vector2.One, Vector2.UnitX),
        new PulledStringData(Vector2.One, Vector2.One, Vector2.UnitY, Vector2.UnitX),
        new PulledStringData(Vector2.One, Vector2.UnitY, Vector2.UnitY, Vector2.UnitX),
        new PulledStringData(Vector2.UnitY, Vector2.One, Vector2.UnitY, Vector2.Zero),

        // String length zero cardinal directions by 1
        new PulledStringData(Vector2.UnitX, Vector2.Zero, Vector2.UnitX, Vector2.UnitX),
        new PulledStringData(new Vector2(-1, 0), Vector2.Zero, new Vector2(-1, 0), new Vector2(-1, 0)),
        new PulledStringData(Vector2.UnitY, Vector2.Zero, Vector2.UnitY, Vector2.UnitY),
        new PulledStringData(new Vector2(0, -1), Vector2.Zero, new Vector2(0, -1), new Vector2(0, -1)),

        // String length zero cardinal directions larger
        // X
        new PulledStringData(new Vector2(10, 0), Vector2.Zero, new Vector2(10, 0), new Vector2(10, 0)),
        new PulledStringData(new Vector2(25, 0), Vector2.Zero, new Vector2(25, 0), new Vector2(25, 0)),
        new PulledStringData(new Vector2(50, 0), Vector2.Zero, new Vector2(50, 0), new Vector2(50, 0)),
        new PulledStringData(new Vector2(75, 0), Vector2.Zero, new Vector2(75, 0), new Vector2(75, 0)),
        new PulledStringData(new Vector2(100, 0), Vector2.Zero, new Vector2(100, 0), new Vector2(100, 0)),
        // -X
        new PulledStringData(new Vector2(-10, 0), Vector2.Zero, new Vector2(-10, 0), new Vector2(-10, 0)),
        new PulledStringData(new Vector2(-25, 0), Vector2.Zero, new Vector2(-25, 0), new Vector2(-25, 0)),
        new PulledStringData(new Vector2(-50, 0), Vector2.Zero, new Vector2(-50, 0), new Vector2(-50, 0)),
        new PulledStringData(new Vector2(-75, 0), Vector2.Zero, new Vector2(-75, 0), new Vector2(-75, 0)),
        new PulledStringData(new Vector2(-100, 0), Vector2.Zero, new Vector2(-100, 0), new Vector2(-100, 0)),
        // Y
        new PulledStringData(new Vector2(0, 10), Vector2.Zero, new Vector2(0, 10), new Vector2(0, 10)),
        new PulledStringData(new Vector2(0, 25), Vector2.Zero, new Vector2(0, 25), new Vector2(0, 25)),
        new PulledStringData(new Vector2(0, 50), Vector2.Zero, new Vector2(0, 50), new Vector2(0, 50)),
        new PulledStringData(new Vector2(0, 75), Vector2.Zero, new Vector2(0, 75), new Vector2(0, 75)),
        new PulledStringData(new Vector2(0, 100), Vector2.Zero, new Vector2(0, 100), new Vector2(0, 100)),
        // -Y
        new PulledStringData(new Vector2(0, -10), Vector2.Zero, new Vector2(0, -10), new Vector2(0, -10)),
        new PulledStringData(new Vector2(0, -25), Vector2.Zero, new Vector2(0, -25), new Vector2(0, -25)),
        new PulledStringData(new Vector2(0, -50), Vector2.Zero, new Vector2(0, -50), new Vector2(0, -50)),
        new PulledStringData(new Vector2(0, -75), Vector2.Zero, new Vector2(0, -75), new Vector2(0, -75)),
        new PulledStringData(new Vector2(0, -100), Vector2.Zero, new Vector2(0, -100), new Vector2(0, -100)),

        // String length zero cardinal directions larger with string length
        // X
        new PulledStringData(new Vector2(10, 0), new Vector2(5, 5), new Vector2(10, 0), new Vector2(5, 0)),
        new PulledStringData(new Vector2(25, 0), new Vector2(5, 5), new Vector2(25, 0), new Vector2(20, 0)),
        new PulledStringData(new Vector2(50, 0), new Vector2(5, 5), new Vector2(50, 0), new Vector2(45, 0)),
        new PulledStringData(new Vector2(75, 0), new Vector2(5, 5), new Vector2(75, 0), new Vector2(70, 0)),
        new PulledStringData(new Vector2(100, 0), new Vector2(5, 5), new Vector2(100, 0), new Vector2(95, 0)),
        // -X
        new PulledStringData(new Vector2(-10, 0), new Vector2(5, 5), new Vector2(-10, 0), new Vector2(-5, 0)),
        new PulledStringData(new Vector2(-25, 0), new Vector2(5, 5), new Vector2(-25, 0), new Vector2(-20, 0)),
        new PulledStringData(new Vector2(-50, 0), new Vector2(5, 5), new Vector2(-50, 0), new Vector2(-45, 0)),
        new PulledStringData(new Vector2(-75, 0), new Vector2(5, 5), new Vector2(-75, 0), new Vector2(-70, 0)),
        new PulledStringData(new Vector2(-100, 0), new Vector2(5, 5), new Vector2(-100, 0), new Vector2(-95, 0)),
        // Y
        new PulledStringData(new Vector2(0, 10), new Vector2(5, 5), new Vector2(0, 10), new Vector2(0, 5)),
        new PulledStringData(new Vector2(0, 25), new Vector2(5, 5), new Vector2(0, 25), new Vector2(0, 20)),
        new PulledStringData(new Vector2(0, 50), new Vector2(5, 5), new Vector2(0, 50), new Vector2(0, 45)),
        new PulledStringData(new Vector2(0, 75), new Vector2(5, 5), new Vector2(0, 75), new Vector2(0, 70)),
        new PulledStringData(new Vector2(0, 100), new Vector2(5, 5), new Vector2(0, 100), new Vector2(0, 95)),
        // -Y
        new PulledStringData(new Vector2(0, -10), new Vector2(5, 5), new Vector2(0, -10), new Vector2(0, -5)),
        new PulledStringData(new Vector2(0, -25), new Vector2(5, 5), new Vector2(0, -25), new Vector2(0, -20)),
        new PulledStringData(new Vector2(0, -50), new Vector2(5, 5), new Vector2(0, -50), new Vector2(0, -45)),
        new PulledStringData(new Vector2(0, -75), new Vector2(5, 5), new Vector2(0, -75), new Vector2(0, -70)),
        new PulledStringData(new Vector2(0, -100), new Vector2(5, 5), new Vector2(0, -100), new Vector2(0, -95)),

        // 600 random integers
        new PulledStringData(new Vector2(75178, 29881), new Vector2(48746, 17865), new Vector2(43446, 54166), new Vector2(61430.34f, 12741.199f)),
        new PulledStringData(new Vector2(16217, 61268), new Vector2(65189, 2163), new Vector2(27460, 34393), new Vector2(14490.627f, 59105.758f)),
        new PulledStringData(new Vector2(34832, 69736), new Vector2(47363, 79549), new Vector2(27964, 56641), new Vector2(4599.7812f, 8500.734f)),
        new PulledStringData(new Vector2(66270, 3879), new Vector2(52048, 90147), new Vector2(12312, 4060), new Vector2(15140.457f, -12981.457f)),
        new PulledStringData(new Vector2(54533, 79041), new Vector2(87920, 89181), new Vector2(71930, 66414), new Vector2(-10484.719f, 19009.207f)),
        new PulledStringData(new Vector2(41118, 47422), new Vector2(73804, 45520), new Vector2(24448, 93136), new Vector2(29322.686f, 2487.1016f)),
        new PulledStringData(new Vector2(81535, 12055), new Vector2(26943, 51532), new Vector2(50743, 56440), new Vector2(58244.05f, -13850.863f)),
        new PulledStringData(new Vector2(80119, 63464), new Vector2(38520, 67068), new Vector2(26330, 73014), new Vector2(59636.02f, 6663.9883f)),
        new PulledStringData(new Vector2(49482, 73086), new Vector2(8955, 82536), new Vector2(88278, 18737), new Vector2(40529.375f, 71185.805f)),
        new PulledStringData(new Vector2(8337, 59188), new Vector2(8714, 90590), new Vector2(91067, 79642), new Vector2(-346.3291f, 51594.055f)),
        new PulledStringData(new Vector2(42598, 30328), new Vector2(84729, 99533), new Vector2(38618, 1286), new Vector2(-42096.977f, 27507.611f)),
        new PulledStringData(new Vector2(32516, 91177), new Vector2(27645, 24594), new Vector2(58904, 24169), new Vector2(7412.3535f, 80876.68f)),
        new PulledStringData(new Vector2(90541, 88129), new Vector2(70020, 78444), new Vector2(50025, 26874), new Vector2(27404.559f, 54211.383f)),
        new PulledStringData(new Vector2(87323, 19579), new Vector2(3422, 14504), new Vector2(47641, 22358), new Vector2(83921.79f, 17982.805f)),
        new PulledStringData(new Vector2(70467, 48111), new Vector2(85975, 46594), new Vector2(46957, 53045), new Vector2(33278.785f, 6101.3164f)),
        new PulledStringData(new Vector2(11165, 96769), new Vector2(89459, 22184), new Vector2(90672, 6468), new Vector2(-74807.62f, 90636.23f)),
        new PulledStringData(new Vector2(96989, 95770), new Vector2(17653, 53941), new Vector2(54930, 87641), new Vector2(81340.766f, 70803.195f)),
        new PulledStringData(new Vector2(38838, 31561), new Vector2(96152, 37327), new Vector2(92106, 25405), new Vector2(-39544.055f, 9941.387f)),
        new PulledStringData(new Vector2(28068, 44653), new Vector2(87778, 78049), new Vector2(30664, 53026), new Vector2(-12071.039f, -24757.797f)),
        new PulledStringData(new Vector2(61016, 1082), new Vector2(86411, 41254), new Vector2(5927, 47730), new Vector2(55902.152f, -40099.69f)),
        new PulledStringData(new Vector2(43606, 17570), new Vector2(41232, 65244), new Vector2(60612, 33681), new Vector2(4703.074f, -4047.6582f)),
        new PulledStringData(new Vector2(95405, 38671), new Vector2(28886, 56619), new Vector2(61801, 37957), new Vector2(67840.52f, 21741.422f)),
        new PulledStringData(new Vector2(68962, 87244), new Vector2(21022, 73990), new Vector2(18910, 8579), new Vector2(48112.492f, 77785.09f)),
        new PulledStringData(new Vector2(25931, 90099), new Vector2(31258, 640), new Vector2(5336, 14857), new Vector2(25701.146f, 89459.016f)),
        new PulledStringData(new Vector2(48338, 27082), new Vector2(26049, 74690), new Vector2(45337, 41327), new Vector2(23513.316f, 4453.0273f)),
        new PulledStringData(new Vector2(75866, 53571), new Vector2(70297, 39152), new Vector2(8571, 43647), new Vector2(68223.26f, 14651.078f)),
        new PulledStringData(new Vector2(9381, 59762), new Vector2(44793, 39129), new Vector2(93098, 26408), new Vector2(-33222.195f, 47677.258f)),
        new PulledStringData(new Vector2(58783, 11030), new Vector2(90337, 27868), new Vector2(86696, 42385), new Vector2(10575.484f, -12538.279f)),
        new PulledStringData(new Vector2(90643, 43508), new Vector2(73503, 97755), new Vector2(9846, 33719), new Vector2(64034.414f, -47616.805f)),
        new PulledStringData(new Vector2(51567, 23446), new Vector2(12434, 95469), new Vector2(52616, 68984), new Vector2(39310.406f, 7376.574f)),
        new PulledStringData(new Vector2(96411, 19214), new Vector2(5899, 19305), new Vector2(16631, 35487), new Vector2(91469.586f, 8670.071f)),
        new PulledStringData(new Vector2(27652, 93338), new Vector2(53047, 34162), new Vector2(45416, 31600), new Vector2(-8380.871f, 68266.69f)),
        new PulledStringData(new Vector2(73926, 77916), new Vector2(10672, 42400), new Vector2(1822, 34804), new Vector2(71752.85f, 36404.375f)),
        new PulledStringData(new Vector2(50840, 47249), new Vector2(49574, 39431), new Vector2(46806, 59981), new Vector2(24696.639f, 13746.777f)),
        new PulledStringData(new Vector2(60764, 59742), new Vector2(30447, 23138), new Vector2(63699, 71867), new Vector2(43754.5f, 40551.406f)),
        new PulledStringData(new Vector2(44863, 14583), new Vector2(24107, 86091), new Vector2(50725, 39115), new Vector2(21299.07f, -3587.588f)),
        new PulledStringData(new Vector2(97938, 50194), new Vector2(40342, 45158), new Vector2(84624, 33148), new Vector2(59860.086f, 35278.53f)),
        new PulledStringData(new Vector2(22318, 97887), new Vector2(42982, 28154), new Vector2(97746, 21655), new Vector2(-18398.16f, 88866.59f)),
        new PulledStringData(new Vector2(47240, 38353), new Vector2(3494, 1727), new Vector2(34589, 6034), new Vector2(43945.188f, 37778.227f)),
        new PulledStringData(new Vector2(57279, 98831), new Vector2(11889, 72924), new Vector2(61170, 62012), new Vector2(45549.13f, 86939.67f)),
        new PulledStringData(new Vector2(64666, 70601), new Vector2(76093, 69280), new Vector2(13783, 58836), new Vector2(48793.39f, 2845.0156f)),
        new PulledStringData(new Vector2(46651, 4379), new Vector2(5475, 62557), new Vector2(52446, 49182), new Vector2(41194.348f, -738.05566f)),
        new PulledStringData(new Vector2(21028, 33965), new Vector2(9797, 4339), new Vector2(3098, 7620), new Vector2(19291.85f, 29694.676f)),
        new PulledStringData(new Vector2(22559, 92695), new Vector2(17044, 78809), new Vector2(14521, 99825), new Vector2(13046.606f, 27301.797f)),
        new PulledStringData(new Vector2(39932, 51900), new Vector2(10810, 75655), new Vector2(86774, 35056), new Vector2(29139.965f, 47540.105f)),
        new PulledStringData(new Vector2(31178, 32475), new Vector2(88360, 27626), new Vector2(36762, 6815), new Vector2(-44826.062f, 18385.242f)),
        new PulledStringData(new Vector2(69579, 69647), new Vector2(10657, 25917), new Vector2(42166, 35567), new Vector2(59510.438f, 61154.17f)),
        new PulledStringData(new Vector2(87297, 84246), new Vector2(42296, 82364), new Vector2(96080, 82046), new Vector2(48561.688f, 51168.59f)),
        new PulledStringData(new Vector2(39955, 9331), new Vector2(92640, 54908), new Vector2(70286, 93870), new Vector2(2376.5f, -40856.715f)),
        new PulledStringData(new Vector2(40693, 5604), new Vector2(50090, 67018), new Vector2(20841, 36026), new Vector2(10033.949f, -47393.598f)),
        new PulledStringData(new Vector2(56592, 83203), new Vector2(42865, 90629), new Vector2(7974, 42582), new Vector2(40812.395f, -1061.7578f)),
        new PulledStringData(new Vector2(66784, 86435), new Vector2(47544, 48621), new Vector2(92518, 24433), new Vector2(20750.172f, 74277.97f)),
        new PulledStringData(new Vector2(29855, 56234), new Vector2(15539, 59692), new Vector2(58480, 35090), new Vector2(14502.165f, 47021.773f)),
        new PulledStringData(new Vector2(34957, 41170), new Vector2(84238, 77902), new Vector2(93773, 66915), new Vector2(-31734.883f, -6420.324f)),
        new PulledStringData(new Vector2(11016, 49007), new Vector2(18778, 42634), new Vector2(95476, 64982), new Vector2(-6971.1875f, 36764.727f)),
        new PulledStringData(new Vector2(36368, 50873), new Vector2(2968, 24001), new Vector2(42348, 13912), new Vector2(33402.445f, 49898.77f)),
        new PulledStringData(new Vector2(36207, 71308), new Vector2(98049, 22), new Vector2(41151, 87791), new Vector2(36196.688f, 71286f)),
        new PulledStringData(new Vector2(85075, 86377), new Vector2(54807, 6866), new Vector2(11079, 41331), new Vector2(83235.57f, 79514.87f)),
        new PulledStringData(new Vector2(28937, 8798), new Vector2(65062, 50360), new Vector2(61741, 38250), new Vector2(-21858.324f, -22670.895f)),
        new PulledStringData(new Vector2(75594, 53311), new Vector2(84862, 84190), new Vector2(22119, 27503), new Vector2(22667.29f, -12498.633f)),
        new PulledStringData(new Vector2(47747, 19606), new Vector2(7804, 62592), new Vector2(16661, 56348), new Vector2(40556.156f, -4713.6543f)),
        new PulledStringData(new Vector2(94157, 78268), new Vector2(55062, 96424), new Vector2(3170, 44932), new Vector2(87405.516f, -17428.406f)),
        new PulledStringData(new Vector2(42117, 60231), new Vector2(1454, 32205), new Vector2(97201, 73226), new Vector2(40663.84f, 59136.27f)),
        new PulledStringData(new Vector2(41487, 56321), new Vector2(86221, 92499), new Vector2(69728, 55360), new Vector2(-27819.18f, 1295.9023f)),
        new PulledStringData(new Vector2(55735, 2125), new Vector2(36980, 10127), new Vector2(2446, 85337), new Vector2(55444.742f, -8001.6885f)),
        new PulledStringData(new Vector2(95693, 23552), new Vector2(8855, 50711), new Vector2(81888, 79132), new Vector2(86961.44f, 15114.303f)),
        new PulledStringData(new Vector2(53222, 36770), new Vector2(2676, 70871), new Vector2(61386, 28515), new Vector2(50546.41f, 35527.137f)),
        new PulledStringData(new Vector2(67790, 37402), new Vector2(15450, 56696), new Vector2(40363, 96290), new Vector2(54836.582f, 6500.3184f)),
        new PulledStringData(new Vector2(84421, 54680), new Vector2(78833, 55876), new Vector2(77764, 52675), new Vector2(27428.781f, 16075.18f)),
        new PulledStringData(new Vector2(93104, 2693), new Vector2(22065, 28997), new Vector2(26972, 35717), new Vector2(77561.305f, -17889.023f)),
        new PulledStringData(new Vector2(1634, 81100), new Vector2(72919, 42370), new Vector2(86707, 89805), new Vector2(-34043.406f, 44147.86f)),
        new PulledStringData(new Vector2(15559, 87448), new Vector2(90312, 36468), new Vector2(64615, 43528), new Vector2(-30873.09f, 56168.945f)),
        new PulledStringData(new Vector2(28777, 61782), new Vector2(30013, 46811), new Vector2(1717, 11521), new Vector2(21981.812f, 16186.566f)),
        new PulledStringData(new Vector2(11654, 91011), new Vector2(45839, 76041), new Vector2(57902, 17415), new Vector2(-33449.656f, 77445.31f)),
        new PulledStringData(new Vector2(10193, 62642), new Vector2(80741, 25417), new Vector2(93931, 31376), new Vector2(-45182.566f, 44144.766f)),
        new PulledStringData(new Vector2(46460, 38994), new Vector2(97491, 31243), new Vector2(81219, 49557), new Vector2(1128.0273f, 11334.012f)),
        new PulledStringData(new Vector2(54916, 44883), new Vector2(86749, 56136), new Vector2(75815, 42709), new Vector2(-10513.777f, 8024.324f)),
        new PulledStringData(new Vector2(59842, 46869), new Vector2(12451, 43639), new Vector2(49093, 35389), new Vector2(47646.277f, 38077.637f)),
        new PulledStringData(new Vector2(78666, 89590), new Vector2(1095, 3818), new Vector2(47927, 79836), new Vector2(77677.97f, 87944.15f)),
        new PulledStringData(new Vector2(6161, 18824), new Vector2(31706, 12021), new Vector2(51035, 28719), new Vector2(-11555.037f, 8854.629f)),
        new PulledStringData(new Vector2(45864, 11591), new Vector2(96911, 5081), new Vector2(18042, 50028), new Vector2(44031.926f, 6510.908f)),
        new PulledStringData(new Vector2(21357, 77563), new Vector2(90388, 73111), new Vector2(48284, 8587), new Vector2(-66922.34f, 61863.086f)),
        new PulledStringData(new Vector2(45975, 56635), new Vector2(72458, 87028), new Vector2(86406, 835), new Vector2(-26480.656f, 55934.812f)),
        new PulledStringData(new Vector2(88918, 3580), new Vector2(11864, 80777), new Vector2(13641, 62892), new Vector2(79094.4f, -41711.832f)),
        new PulledStringData(new Vector2(4167, 70077), new Vector2(72927, 15139), new Vector2(81516, 38624), new Vector2(-25098.35f, 56210.46f)),
        new PulledStringData(new Vector2(22182, 22782), new Vector2(67719, 18417), new Vector2(86820, 23734), new Vector2(-25578.766f, 9725.632f)),
        new PulledStringData(new Vector2(37591, 77831), new Vector2(97423, 29337), new Vector2(69731, 37887), new Vector2(-9635.445f, 52171.418f)),
        new PulledStringData(new Vector2(70649, 80426), new Vector2(19007, 40395), new Vector2(46066, 11036), new Vector2(51761.617f, 75901.164f)),
        new PulledStringData(new Vector2(89487, 46612), new Vector2(90958, 11019), new Vector2(10335, 1047), new Vector2(19711.242f, 39543.28f)),
        new PulledStringData(new Vector2(67376, 90799), new Vector2(80788, 87615), new Vector2(64877, 961), new Vector2(-13404.461f, 89602.43f)),
        new PulledStringData(new Vector2(11632, 3649), new Vector2(77872, 22933), new Vector2(36269, 31837), new Vector2(-13136.719f, -18093.03f)),
        new PulledStringData(new Vector2(20374, 17535), new Vector2(63906, 62938), new Vector2(75273, 32961), new Vector2(-38020.22f, -8035.0156f)),
        new PulledStringData(new Vector2(67620, 79729), new Vector2(47663, 72487), new Vector2(12, 36704), new Vector2(67596.305f, 7242.008f)),
        new PulledStringData(new Vector2(77477, 77508), new Vector2(84143, 46875), new Vector2(5747, 2204), new Vector2(8169.0938f, 50928.11f)),
        new PulledStringData(new Vector2(90070, 89686), new Vector2(95356, 44804), new Vector2(72981, 69435), new Vector2(47846.273f, 49513.84f)),
        new PulledStringData(new Vector2(90183, 85876), new Vector2(49968, 98442), new Vector2(37031, 67170), new Vector2(53422.953f, 19197.477f)),
        new PulledStringData(new Vector2(84293, 21960), new Vector2(27915, 69175), new Vector2(37730, 99354), new Vector2(65162.4f, -28416.398f)),
        new PulledStringData(new Vector2(67281, 75671), new Vector2(30534, 42058), new Vector2(94137, 56476), new Vector2(39287.05f, 58876.477f)),
        new PulledStringData(new Vector2(63314, 86800), new Vector2(45324, 12708), new Vector2(62659, 94910), new Vector2(55064.4f, 74304.27f)),
        new PulledStringData(new Vector2(80424, 22030), new Vector2(31520, 82766), new Vector2(12529, 92278), new Vector2(69839.08f, -55929.58f)),
    ];

    public record struct PulledStringData(Vector2 position, Vector2 string_length_lines, Vector2 delta, Vector2? result);
}
