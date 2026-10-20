class PotionStats {
    private int healthRestore;
    private int toxicity;

    public PotionStats(int healthRestore, int toxicity) {
        this.healthRestore = healthRestore;
        this.toxicity = toxicity;
    }

    public int getHealthRestore() { return healthRestore; }
    public void setHealthRestore(int health) { this.healthRestore = health; }

    public int getToxicity() { return toxicity; }
    public void setToxicity(int tox) { this.toxicity = tox; }
}

class Transmuter {
    public void transmute(PotionStats stats) {
        int temp = stats.getHealthRestore();
        stats.setHealthRestore(-stats.getToxicity());
        stats.setToxicity(temp);
    }
}

public class Main {
    public static void main(String[] args) {
        PotionStats myPotion = new PotionStats(50, 10);
        System.out.println("Before: Health=" + myPotion.getHealthRestore() + ", Toxicity=" + myPotion.getToxicity());

        Transmuter transmuter = new Transmuter();
        transmuter.transmute(myPotion);

        System.out.println("After: Health=" + myPotion.getHealthRestore() + ", Toxicity=" + myPotion.getToxicity());
    }
}
