public enum GameState{
    playerTurn,
    enemyTurn,
    battleEnd,
    inShop,
    gameWin
}

class GameManager{
    public GameState currentState;
    Enemy newEnemy;
    Player newPlayer;
    Random rnd = new Random();
    int roundCounter = 1;
    public Enemy generateEnemy(){

        if(newEnemy == null){
            newEnemy  = new Bob("Bob", 25, 10);
        }else if(roundCounter == 10){
            newEnemy = new Aldo("Aldo", 300, 50);
        }
        else{
            int enemyType = rnd.Next(1,3);
            switch(enemyType){
                case 1:
                    newEnemy  = new Bob("Bob", newEnemy.MaxHP + rnd.Next(10,21), newEnemy.Damage + rnd.Next(1,6));
                    break;
                case 2:
                    newEnemy  = new Ashe("Ashe", newEnemy.MaxHP + rnd.Next(5,11), newEnemy.Damage + rnd.Next(5,11));
                    break;
                case 3:
                    newEnemy  = new Rob("Rob", newEnemy.MaxHP + rnd.Next(5,11), newEnemy.Damage + rnd.Next(1,6));
                    break;
            }
        }
        
        return newEnemy;
    }

    public void newRound(){
        roundCounter++;
        if(roundCounter == 5){
            currentState = GameState.inShop;
        }else{
            currentState = GameState.playerTurn;
        }
    }

    public Player generatePlayer(string name){
        newPlayer  = new Player(name, 100, 50);
        return newPlayer;
    }

    public void switchTurn(){
        if(currentState == GameState.playerTurn){
            currentState = GameState.enemyTurn;
        }else{
            currentState = GameState.playerTurn;
        }
        checkAlive();
    }
    public void checkAlive(){
        if(roundCounter >= 11 && newEnemy.CurrentHP == 0){
            currentState = GameState.gameWin;
        }
        else if(newEnemy.CurrentHP == 0){
            currentState = GameState.battleEnd;
        }
    }

    public Item generateDrops(){
        Item newItem;
        if(rnd.Next(1,3) > 1){
            newItem  = new Antidote("Antidote", 1, null);
        }else{
            newItem  = new Potion("Potion", 1, null);
        }
        return newItem;
    }

    public int generateGold(){
        int gold = rnd.Next(roundCounter*5, roundCounter*15);

        return gold;
    }
}