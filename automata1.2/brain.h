#ifndef BRAIN_H
#define BRAIN_H

#include <QStack>
#include <QMainWindow>

#include <functional>

using Func = std::function<void()>;

class Brain
{
private:
    Func activeState;

public:
    Brain() = default;

    void update() {
        if (activeState != nullptr) {
            activeState();
        }
    }

    void setState(Func state) {
        activeState = state;
    }
};

#endif // BRAIN_H
