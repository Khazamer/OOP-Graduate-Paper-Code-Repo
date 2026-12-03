import java.math.BigDecimal;
import java.math.RoundingMode;

public class Main {
    public static void main(String[] args) {
        // double uses binary floating point, so this sum is not exactly 0.3.
        System.out.println("double 0.1 + 0.2 = " + (0.1 + 0.2));

        // Construct BigDecimal from strings to preserve the intended decimal values.
        BigDecimal decimalSum = new BigDecimal("0.1").add(new BigDecimal("0.2"));
        System.out.println("BigDecimal 0.1 + 0.2 = " + decimalSum);

        BigDecimal tax = new BigDecimal("10.05").multiply(new BigDecimal("0.10"));
        System.out.println("10% tax on 10.05, rounded to 2 places = "
                + tax.setScale(2, RoundingMode.HALF_UP));

        // Java byte is signed; narrowing 200 keeps its low 8 bits, yielding -56.
        byte redChannel = (byte) 200;
        System.out.println("Java byte channel = " + redChannel);
        System.out.println("Unsigned RGB channel = " + Byte.toUnsignedInt(redChannel));
    }
}
