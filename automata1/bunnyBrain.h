#ifndef BUNNYBRAIN_H
#define BUNNYBRAIN_H

/// Мозг кролика
class BunnyBrain
{
private:
    /// Ищет ли морковку
    bool isActive;
    /// Идёт в норку
    bool goHome;
public:
    BunnyBrain() : isActive(true), goHome(false) {}

    /// Морковка взята
    void CarrotTaked() {
        isActive = false;
        goHome = true;
    }

    /// Морковка положена в норку
    void CarrotDropped() {
        isActive = true;
        goHome = false;
    }

    /// Активен ли
    bool iAmIsActive() {
        return isActive;
    }
};

#endif // BUNNYBRAIN_H
